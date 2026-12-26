// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace KofXiOnline
{
    // One positive result per menu. No retained handle, path on disk or shared verdict.
    internal sealed class QrImageCache
    {
        readonly object gate = new object();
        readonly long size;
        readonly string digest;
        string verifiedPath, verifiedStamp;

        internal QrImageCache(long size, string digest)
        {
            this.size = size;
            this.digest = digest;
        }

        [DllImport("kernel32.dll", ExactSpelling=true)]
        static extern bool GetFileInformationByHandleEx(SafeFileHandle file, int kind,
            [Out] byte[] data, int length);

        [DllImport("kernel32.dll", ExactSpelling=true)]
        static extern bool DeviceIoControl(SafeFileHandle file, uint code, IntPtr input,
            int inputSize, [Out] byte[] output, int outputSize, out int returned, IntPtr overlapped);

        // FileIdInfo = volume serial + 128-bit file ID. FileBasicInfo contains
        // creation, access, write and change times. Access time is not a revision.
        static string Stamp(FileStream stream)
        {
            var file = stream.SafeFileHandle;
            var id = new byte[24];
            var basic = new byte[40];
            var usn = new byte[1024];
            int count;
            const uint ReadFileUsnData = 0x900eb;
            if (!GetFileInformationByHandleEx(file,18,id,id.Length) ||
                !GetFileInformationByHandleEx(file,0,basic,basic.Length) ||
                !DeviceIoControl(file,ReadFileUsnData,IntPtr.Zero,0,usn,usn.Length,out count,IntPtr.Zero) ||
                count < 60 || BitConverter.ToInt32(usn,0) != count ||
                BitConverter.ToUInt16(usn,4) != 2 || BitConverter.ToInt64(usn,24) <= 0 ||
                BitConverter.ToInt64(basic,24) <= 0 ||
                BitConverter.ToInt64(id,8) != BitConverter.ToInt64(usn,8))
                return null;
            return Convert.ToBase64String(id) + Convert.ToBase64String(basic,0,8) +
                Convert.ToBase64String(basic,16,20) + Convert.ToBase64String(usn,24,8);
        }

        internal bool Valid(string path)
        {
            lock (gate)
            {
                try
                {
                    if (!LocalEdition.Local(path))
                    {
                        // Nearby also probes absent locations before the selected file.
                        if (verifiedPath == path) verifiedStamp = null;
                        return false;
                    }
                    using (var file = File.OpenRead(path))
                    {
                        string known = verifiedPath == path ? verifiedStamp : null;
                        verifiedStamp = null;
                        if (file.Length != size) return false;
                        string start = Stamp(file);
                        // FileShare.Read excludes ordinary writes and replacement during hashing.
                        if ((start == null || start != known) && PackageFiles.Hash(file) != digest)
                            return false;
                        if (file.Length != size || !LocalEdition.Local(path)) return false;
                        if (start == null) return true; // No reliable stamp, never cache.
                        // Resolve the path again while the original handle is still open.
                        using (var current = File.OpenRead(path))
                        {
                            if (current.Length != size || start != Stamp(current)) return false;
                        }
                        verifiedPath = path;
                        verifiedStamp = start;
                        return true;
                    }
                }
                catch (Exception)
                {
                    verifiedStamp = null;
                    return false;
                }
            }
        }
    }
}
