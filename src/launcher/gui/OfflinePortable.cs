// SPDX-License-Identifier: GPL-3.0-or-later
// Dedicated offline PCSX2 profile. This code never starts an online run.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using F = KofXiOnline.PackageFiles;

namespace KofXiOnline
{
    internal static class OfflinePortable
    {
        private const string Exe = "pcsx2-qt.exe";
        private const string Portable = "../profile";
        private const string Stamp = "KXI-OFFLINE-1";
        private static readonly StringComparer Names = StringComparer.OrdinalIgnoreCase;

        internal static string Text(string lang, bool action)
        {
            switch (lang)
            {
                case "ko": return action ? "동봉 PCSX2 사용" : "동봉 PCSX2 (오프라인 전용)";
                case "ja": return action ? "同梱のPCSX2を使用" : "同梱のPCSX2（オフライン専用）";
                case "zh-CN": return action ? "使用内置 PCSX2" : "内置 PCSX2（仅限离线）";
                case "zh-TW": return action ? "使用內附 PCSX2" : "內附 PCSX2（僅限離線）";
                default: return action ? "Use bundled PCSX2" : "Bundled PCSX2 (offline only)";
            }
        }

        private static void Require(bool valid)
        {
            if (!valid) throw new InvalidDataException();
        }

        private static string Digest(string text)
        {
            using (var data = new MemoryStream(Encoding.UTF8.GetBytes(text))) return F.Hash(data);
        }

        private static string Absolute(string input)
        {
            Require(!String.IsNullOrWhiteSpace(input) && input.Length > 3 &&
                input[1] == ':' && input[2] == '\\' && input.IndexOf(':', 2) < 0 &&
                Path.GetFullPath(input) == input &&
                new DriveInfo(input.Substring(0, 3)).DriveType != DriveType.Network);
            return input.TrimEnd('\\');
        }

        internal static string Home(string root)
        {
            string appData = Absolute(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
            return Path.Combine(appData, "KXI", "Offline", Digest(Absolute(root).ToUpperInvariant()).Substring(0, 24));
        }

        // Inspect parents before creation, including reparse points. Reject links,
        // inaccessible items and wrong object types instead of traversing them.
        private static void DirectoryAt(string dir, bool create)
        {
            if (dir.Length <= 3) return;
            DirectoryAt(Path.GetDirectoryName(dir), create);
            FileAttributes attr;
            try { attr = File.GetAttributes(dir); }
            catch (FileNotFoundException)
            {
                if (!create) throw;
                Directory.CreateDirectory(dir);
                attr = File.GetAttributes(dir);
            }
            Require((attr & (FileAttributes.Directory | FileAttributes.ReparsePoint)) == FileAttributes.Directory);
        }

        private static string ReadSmall(string path, int limit)
        {
            Require(LocalEdition.Local(path) && new FileInfo(path).Length <= limit);
            return File.ReadAllText(path, new UTF8Encoding(false, true));
        }

        private static void NewText(string path, string text)
        {
            using (var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            using (var writer = new StreamWriter(stream, new UTF8Encoding(false, true)))
                writer.Write(text);
        }

        private static string Bios(string root)
        {
            var json = new JavaScriptSerializer { MaxJsonLength = 65536, RecursionLimit = 4 };
            var assets = json.Deserialize<Dictionary<string,string>>(ReadSmall(LocalEdition.Paths(root), 65536));
            string bios = assets["bios"];
            Require(LocalEdition.Local(bios) && bios.IndexOfAny(new[] {'\r','\n','\0'}) < 0);
            F.Check(bios, LocalEdition.BiosHash);
            return bios;
        }

        private static Dictionary<string,string> Inventory()
        {
            string prefix = F.Folder + @"\runtime\";
            var entries = new Dictionary<string,string>(Names);
            foreach (var item in F.Catalog())
            {
                if (!item.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;
                var key = item.Key.Substring(prefix.Length);
                Require(key.IndexOf(':') < 0 && key.Split('\\').All(t => t.Length > 0 && t != "." && t != ".."));
                entries.Add(key, item.Value);
            }
            Require(entries.ContainsKey(Exe) && !entries.ContainsKey("portable.txt") && !entries.ContainsKey("portable.ini"));
            return entries;
        }

        private static void CheckTree(string dir, string prefix, Dictionary<string,string> expected)
        {
            foreach (var file in Directory.EnumerateFileSystemEntries(dir))
            {
                var attr = File.GetAttributes(file);
                Require((attr & FileAttributes.ReparsePoint) == 0);
                string key = prefix + Path.GetFileName(file);
                if ((attr & FileAttributes.Directory) != 0)
                {
                    Require(expected.Keys.Any(k => k.StartsWith(key + "\\", StringComparison.OrdinalIgnoreCase)));
                    CheckTree(file, key + "\\", expected);
                }
                else Require(expected.ContainsKey(key) || key == "portable.txt");
            }
        }

        // Only absent files can be created. Never repair, delete or update a
        // mismatched binary in place. The whole runtime catalog selects its directory.
        private static string Runtime(string root, string home)
        {
            var entries = Inventory();
            var identity = String.Join("\n", entries.OrderBy(x => x.Key, Names).Select(x => x.Key + "=" + x.Value));
            string dest = Path.Combine(home, "core-" + Digest(identity).Substring(0, 24));
            string source = Path.Combine(root, F.Folder, "runtime");
            DirectoryAt(dest, true);
            CheckTree(dest, "", entries);
            foreach (var item in entries)
            {
                var target = Path.Combine(dest, item.Key);
                if (File.Exists(target)) continue;
                DirectoryAt(Path.GetDirectoryName(target), true);
                File.Copy(Path.Combine(source, item.Key), target, false);
            }
            string portable = Path.Combine(dest, "portable.txt");
            if (!File.Exists(portable)) NewText(portable, Portable);
            Require(ReadSmall(portable, 64) == Portable);
            CheckTree(dest, "", entries);
            foreach (var item in entries) F.Check(Path.Combine(dest, item.Key), item.Value);
            return Path.Combine(dest, Exe);
        }

        // First run only. Import the stock keyboard bindings and shortcuts,
        // never the online INI's PINE slot, display lock, test cards or HUD.
        private static string Initial(string root, string bios)
        {
            string file = Path.Combine(root, F.Folder, "profile.ini");
            string source = ReadSmall(file, 262144);
            var result = new StringBuilder();
            result.AppendLine("[Logging]").AppendLine("EnableFileLogging = true").AppendLine("[UI]").AppendLine("Language = en-US").AppendLine("SettingsVersion = 1").AppendLine("SetupWizardIncomplete = false")
                .AppendLine("[AutoUpdater]").AppendLine("CheckAtStartup = false")
                .AppendLine("[Folders]").AppendLine("Bios = " + Path.GetDirectoryName(bios))
                .AppendLine("MemoryCards = memcards").AppendLine("Savestates = sstates")
                .AppendLine("[Filenames]").AppendLine("BIOS = " + Path.GetFileName(bios))
                .AppendLine("[EmuCore]").AppendLine("EnablePINE = false").AppendLine("EnableFastBoot = true")
                .AppendLine("[MemoryCards]").AppendLine("Slot1_Enable = true").AppendLine("Slot1_Filename = Mcd001.ps2")
                .AppendLine("Slot2_Enable = true").AppendLine("Slot2_Filename = Mcd002.ps2");
            var wanted = new HashSet<string>(new[] { "[InputSources]", "[Hotkeys]", "[Pad]", "[Pad1]", "[Pad2]" });
            var prefs=KofXiOnline.Portable.Read(Path.Combine(root,"settings.xml"),false);
            if(!prefs.ControllerSelected && !String.IsNullOrWhiteSpace(prefs.KeyboardMap)){
                result.AppendLine(Launcher.PadIni(new InputMap(prefs.KeyboardMap,false),null));
                wanted.Remove("[InputSources]");wanted.Remove("[Pad1]");
            }
            bool copying = false;
            using (var reader = new StringReader(source))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line.TrimStart().StartsWith("[", StringComparison.Ordinal)) copying = wanted.Remove(line.Trim());
                    if (copying) result.AppendLine(line);
                }
            }
            Require(wanted.Count == 0);
            return result.ToString();
        }

        // Keep user edits. Reject broken profiles and redirected BIOS, card or
        // state storage instead of letting PCSX2 silently reset an existing INI.
        private static void CheckIni(string ini, string bios)
        {
            var fields = new Dictionary<string,string>(Names);
            string section = "";
            using (var reader = new StringReader(ReadSmall(ini, 4 * 1024 * 1024)))
            {
                string raw;
                while ((raw = reader.ReadLine()) != null)
                {
                    string line = raw.Trim();
                    if (line.StartsWith("[", StringComparison.Ordinal) && line.EndsWith("]", StringComparison.Ordinal))
                        section = line.Substring(1, line.Length - 2).Trim();
                    int sep = line.IndexOf('=');
                    if (sep < 1) continue;
                    string key = section + "/" + line.Substring(0, sep).Trim();
                    switch (key.ToLowerInvariant())
                    {
                        case "memorycards/slot1_filename": case "memorycards/slot2_filename":
                            string card = line.Substring(sep + 1).Trim();
                            Require(card != "." && card != ".." && Path.GetFileName(card) == card && card.IndexOf(':') < 0);
                            break;
                        case "ui/settingsversion": case "folders/bios": case "filenames/bios":
                        case "folders/memorycards": case "folders/savestates": case "emucore/enablepine":
                            fields.Add(key, line.Substring(sep + 1).Trim());
                            break;
                    }
                }
            }
            Require(fields["UI/SettingsVersion"] == "1");
            Require(Names.Equals(fields["Folders/Bios"], Path.GetDirectoryName(bios)));
            Require(Names.Equals(fields["Filenames/BIOS"], Path.GetFileName(bios)));
            Require(Names.Equals(fields["Folders/MemoryCards"], "memcards"));
            Require(Names.Equals(fields["Folders/Savestates"], "sstates"));
            Require(Names.Equals(fields["EmuCore/EnablePINE"], "false") || fields["EmuCore/EnablePINE"] == "0");
        }

        private static FileStream Acquire(string root, string home)
        {
            Require(!home.StartsWith(root + "\\", StringComparison.OrdinalIgnoreCase) &&
                !root.StartsWith(home + "\\", StringComparison.OrdinalIgnoreCase) && !Names.Equals(home, root));
            DirectoryAt(root, false);
            DirectoryAt(home, true);
            string marker = Path.Combine(home, "offline.id");
            if (!File.Exists(marker))
            {
                Require(!Directory.EnumerateFileSystemEntries(home).Any());
                NewText(marker, Stamp + "\n" + Digest(root.ToUpperInvariant()));
            }
            Require(ReadSmall(marker, 128) == Stamp + "\n" + Digest(root.ToUpperInvariant()));
            string lease = Path.Combine(home, "offline.lock");
            if (File.Exists(lease)) Require(LocalEdition.Local(lease));
            return new FileStream(lease, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        }

        private static string PrepareHeld(string root, string home)
        {
            F.Verify(root);
            string bios = Bios(root);
            string exe = Runtime(root, home);
            string data = Path.Combine(home, "profile");
            string ini = Path.Combine(data, "inis", "PCSX2.ini");
            bool fresh = !Directory.Exists(data);
            foreach (string folder in new[] { "inis", "memcards", "sstates" })
                DirectoryAt(Path.Combine(data, folder), true);
            foreach (var card in Directory.EnumerateFileSystemEntries(Path.Combine(data, "memcards")))
                Require((File.GetAttributes(card) & FileAttributes.ReparsePoint) == 0);
            if (fresh) NewText(ini, Initial(root, bios));
            CheckIni(ini, bios);
            return exe;
        }

        // Internal preparation only. No CLI or environment override.
        internal static string Prepare(string root, string home)
        {
            root = Absolute(root);
            home = Absolute(home);
            using (Acquire(root, home)) return PrepareHeld(root, home);
        }

        internal static Process Start(string iso)
        {
            string root = Absolute(F.Root), home = Home(root);
            var lease = Acquire(root, home);
            try
            {
                string exe = PrepareHeld(root, home);
                Require(!String.IsNullOrEmpty(iso) && iso.IndexOf('"') < 0 && File.Exists(iso));
                var info = new ProcessStartInfo(exe, "-portable -- \"" + Path.GetFullPath(iso) + "\"")
                {
                    WorkingDirectory = Path.GetDirectoryName(exe), UseShellExecute = false
                };
                foreach (string key in info.EnvironmentVariables.Keys.Cast<string>().ToArray())
                    if (key.StartsWith("KOFXI_", StringComparison.OrdinalIgnoreCase) ||
                        key.StartsWith("U6_", StringComparison.OrdinalIgnoreCase) ||
                        key.StartsWith("QT_", StringComparison.OrdinalIgnoreCase) ||
                        key.StartsWith("QML", StringComparison.OrdinalIgnoreCase))
                        info.EnvironmentVariables.Remove(key);
                info.EnvironmentVariables["U6_EECLEAR"] = "1";
                var child = Process.Start(info);
                if (child == null) throw new InvalidOperationException();
                child.Exited += delegate { lease.Dispose(); };
                child.EnableRaisingEvents = true;
                return child;
            }
            catch
            {
                lease.Dispose();
                throw;
            }
        }
    }
}

