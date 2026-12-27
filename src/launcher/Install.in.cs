using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using KofXiOnline;
using F=KofXiOnline.PackageFiles;

internal static partial class InstallPlay
{
    const string GuiDigest="@@GUI@@",IsoDigest="61ee07c2e43b9fa9c31a6c922f4edba3fe486f0cc41ea6acc03322aa20cfe6c8",BiosDigest="3b377ce5f7bb8d880260851867a5452b59149aeb8bb189c5df41e3bace7b8e09";
    const string Japanese="3c8b0d6e986815a747755b8fac0b33c05244b66a6aec6c6f9a0e4c6eb8b0883b";
    static string stage="files";
    static string Pick(string title,string filter)
    {
        using(var box=new OpenFileDialog{Title=title,Filter=filter,CheckFileExists=true,RestoreDirectory=true}){
            if(box.ShowDialog()!=DialogResult.OK)throw new OperationCanceledException();
            return box.FileName;
        }
    }
    static void Local(string path)
    {
        if(string.IsNullOrWhiteSpace(path) || !Path.IsPathRooted(path) || path.Length<3 || path[1]!=':' ||
            Path.GetFullPath(path)!=path || new DriveInfo(path.Substring(0,3)).DriveType==DriveType.Network)
            throw new InvalidDataException("local path");
    }
    static void Write(string file,string data)
    {
        using(var f=new FileStream(file,FileMode.CreateNew,FileAccess.Write,FileShare.None))
        using(var w=new StreamWriter(f,new UTF8Encoding(false)))w.Write(data);
    }
    internal static string Install(string src,string dest,string menu,string online,string bios,string display,string profile)
    {
        stage="path";
        Local(dest);Safe(Path.GetDirectoryName(dest));
        if(Directory.Exists(dest)||File.Exists(dest)||!Directory.Exists(Path.GetDirectoryName(dest))||
            Encoding.UTF8.GetByteCount(Path.Combine(dest,F.Folder,@"runs\A-XXXXXX\probe.elf"))>142 ||
            dest.StartsWith(src+"\\",StringComparison.OrdinalIgnoreCase))throw new IOException("destination");
        stage="files";
        F.Verify(src);
        F.Check(Path.Combine(src,F.Menu),GuiDigest);
        stage="profile";
        if(!String.IsNullOrEmpty(profile))Local(profile);
        var prefs=Portable.Read(profile,true);CheckOptions(prefs);
        if(string.IsNullOrEmpty(profile))prefs.Language="en";
        if(!explicitLanguage)F.Language=prefs.Language;
        else if(string.IsNullOrEmpty(profile))prefs.Language=F.Language;
        RequireRuntimeTerms(src);
        stage="assets";
        bool pending=menu==null && bios==null && display==null && online==null;
        if(!pending){
            foreach(var path in new[]{menu,bios}){Local(path);Safe(path);}
            stage="QR-JP";F.Check(menu,Japanese);stage="QR-BIOS";F.Check(bios,BiosDigest);stage="assets";
            if(!String.IsNullOrEmpty(display)){Local(display);Safe(display);}
            if(!String.IsNullOrEmpty(display)&&!DisplayFile(display))throw new InvalidDataException("pcsx2-qt.exe");
            if(String.IsNullOrEmpty(online))online=QConnect(src,dest,menu,bios);
            stage="QR-VERIFY";
            if(!String.IsNullOrEmpty(online)){Local(online);Safe(online);F.Check(online,IsoDigest);}
            if(profile==null||String.IsNullOrWhiteSpace(prefs.Emulator))prefs.Emulator=display??"";
            if(!LocalFile(prefs.Iso,8589934592L)||!String.Equals(Path.GetExtension(prefs.Iso),".iso",StringComparison.OrdinalIgnoreCase))prefs.Iso=menu;
            if(!String.IsNullOrEmpty(online))prefs.NetplayIso=online;
        }
        prefs.QrFolder="";
        stage="path";
        string tmp=Path.Combine(Path.GetDirectoryName(dest),".kxi-"+Guid.NewGuid().ToString("N").Substring(0,12));
        Directory.CreateDirectory(tmp);
        foreach(string item in F.Catalog().Keys){
            string file=Path.Combine(tmp,item);
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            File.Copy(Path.Combine(src,item),file,false);
        }
        stage="files";
        File.Copy(Path.Combine(src,F.Menu),Path.Combine(tmp,F.Menu),false);
        F.Verify(tmp);
        F.Check(Path.Combine(tmp,F.Menu),GuiDigest);
        stage="path";
        if(pending)Write(LocalEdition.Marker(tmp),"KXI-LOCAL1");
        else {
            Write(LocalEdition.Source(tmp),menu);
            Write(LocalEdition.Paths(tmp),new JavaScriptSerializer().Serialize(new {iso=online??"",bios=bios,displaySource=display??""}));
        }
        var displayLanguage=F.Language; try{Portable.Save(prefs,tmp);}finally{F.Language=displayLanguage;}
        File.Copy(Path.Combine(tmp,"settings.xml"),Path.Combine(tmp,"settings.initial"));
        Write(Path.Combine(tmp,"build.id"),GuiDigest);
        Directory.Move(tmp,dest);return online;
    }
    // Only the pinned general build and its predecessor may enter offline maintenance.
    const string PreviousGui="8bda4c7a48fcb4d0f0e396587f4d3765df84f19a669e06b6d0e64584b8649064";
    const string LastRelease="75c92522140953757ae0f0f56ce9785209b07f5455f1184f3d07fda27bca6a96";
        const string GainGui="2a4161d2797a88b6279f316a06c4900fcc04f9b9aa14ff990c2340f9de16a971",OfferGui="0d01bc7cd7be0de3bd9a86bb38258d5fa74ace3a51bac62b72fa64399f2cacf6";
    const string IceParent="3f44c31ef2273986a6fd166f29428c42b4b18b9a25b90e0b241ec72ca5fb5c9d";
    const string PaceGui="a49511407b4ddc0d831d1591627c38acb5647739fdb237d06b7eeeec2c6bfb71";
    const string JoinBase="2abf13485213644206146afdbbe1c6ade298d15c6fcb74b75b0dfa1f9d8d1ce3";
    const string QuickGui="0b4863afca2e378144aa9f36ee409f86927941d532d48c08c2e20bad39fa54f7";
    const string LoadParent="4cdde9ea380d0a9632e8e47426982180ba171c02b07a16797de9bda437d2ec65";
    const string SessionParent="04ce44a94afb367ade0c9dd3f9434f0bb3cb33cf2b354bcfd7779aeabf20312e";
    const string ReadyParent="73b60d525608e1af5b006e9653ba2e72b2e4bfce82e6437347e23ecf76d841f2";
    const string RcParent="9d8f68787f56b16f019f9b5fe16e125001867b80a2d93c70596540ffcd7a917a";
    const string ReleaseOne="954ee43d1ce489dfd149de5c7078d375ebfdaacf0a03bcf61c257e19ae7d0adb";
    const string CacheOne="150844e6128117da67cc305d5c84a30ceb88faad7772c14b9a0909a828bfb06b";
    const string BetaOne="1f2fbc9060f1f4af670dbb44daae5e4e6e2db6f9be2c03c33d12289bf3fe039c";
    const string GH12="26a91a7c33784ab12cc0d82b26959f36732c17e3f1f254293e9da81b4b9dc6db";
    const string VC26M="de2f9e19fe0b1c91c56a69402f1a0f89fecb5aacaaf5e384efbb75b5a0f55286";
    const string VC26L="3c0baec7e906aef2b46cef4fd8bccdea40122d8d332e016498b47f727af2f084";
    const string VC26W="ed01c9c018d43b2e22e5bb761a1d059905b65f0b4e7091e104c475b2de1e3694";
    const string P9VC="55002e43afaa07a68a2bf10b7b17c23481ce6d0b58cc9a96c586c751b2e2f313";
    const string P9EE="5f632c4a84b5b56ffa82aa1ed0d108ed62c7b64b90db818c54fdbd0df3474ca6";
    static bool IsNewFile(string key){string path=key.Replace((char)92,'/');return path=="KOFXI-v06-QR-Order/runtime/msvcp140.dll" || path=="KOFXI-v06-QR-Order/runtime/msvcp140_1.dll" || path=="KOFXI-v06-QR-Order/runtime/msvcp140_2.dll" || path=="KOFXI-v06-QR-Order/runtime/vcruntime140.dll" || path=="KOFXI-v06-QR-Order/runtime/vcruntime140_1.dll" || path=="Engine/node.exe" || path=="Engine/NODE-LICENSE.rtf" || path=="KXI-NOTICES.txt" || path=="KOFXI-v06-QR-Order/runtime/libwebpdemux.dll" || path=="KOFXI-v06-QR-Order/runtime/libwebpmux.dll";}
    const string IconRelease="d1942c2ea18af56ebc367dd2f6ee6cc28eadca53972e64cb519463afa6c41a6a";
    const string SplitRelease="dfc6650e3debb216b9733e0cf094391db077e81b7bf12b6be31effd4c3486c9c";
    const string MessageRelease="effbdd012e9e006ea63f263efcaef70765367a90c10d153bff669a7356432c04";
    const string ReleaseThree="50ecf7cfc93b8bb62a5921e88763651d4a3f554df4efb2cd7a83346de9a12c55";
    const string ReleaseTwo="9d85827572b6f8076c08d28d08cfcd66084fad80aeb37dcfb7a5ef8e392ce2c2";
    static string PriorPin(string relative,string current){
        if(current==CacheOne || current==BetaOne || current==GH12)return null;
        if(current==VC26M)return relative=="KXI-NOTICES.txt"?"0d9029af38294a2b35d41f60785ad87a60f5525667658d6efe1414796d78d8a4":null;
        if(current==VC26L)return relative=="KXI-NOTICES.txt"?"dda94569f8d534d9a5174a506a4853755bcca7bf97e74f901a783783062feba6":null;
        if(current==VC26W)return relative=="KXI-NOTICES.txt"?"edb77b1c3c635388339cd536009df2ecc2e59e3485228916cc86820a7b889365":null;
        var pinned=HistoricalPin(relative,current);if(pinned!=null)return pinned;
        relative=relative.Replace((char)92,'/');
        if(relative=="KOFXI-v06-QR-Order/runtime/Qt6Core.dll")return "e3db1832ca6c1b85f6f3e804fd6e7fa3855e11976921e0e03ca4476063f8084e";
        if(relative=="KOFXI-v06-QR-Order/runtime/Qt6Gui.dll")return "f6939143e0c8b3834adb6ebf812da7273b2ca5a8238a3d52907463514b9a0065";
        if(relative=="KOFXI-v06-QR-Order/runtime/Qt6Network.dll")return "4d7dcf31439baca3ecb8ea84b545be4a8fd3cce6d422d6670d959cc24cc4cca7";
        if(relative=="KOFXI-v06-QR-Order/runtime/Qt6Svg.dll")return "f92739fb81b081be599d91317c8cbfd052ff7630c81f79d8a99c5245fab4d4ce";
        if(relative=="KOFXI-v06-QR-Order/runtime/Qt6Widgets.dll")return "be1e9240db98fd90fecb3f763d87f91ada8fcf0139d71e482119d696c587edbe";
        if(relative=="KOFXI-v06-QR-Order/runtime/QtPlugins/generic/qtuiotouchplugin.dll")return "426ab01e5a8b28077de2856a6a740d85ef33cf853e7cfa5311ab1f8379df85b8";
        if(relative=="KOFXI-v06-QR-Order/runtime/QtPlugins/iconengines/qsvgicon.dll")return "dae4df4ed4f6aaabc9269d3756e088074c651581cbbb46b79646c61e6d0a4490";
        if(relative=="KOFXI-v06-QR-Order/runtime/QtPlugins/imageformats/qgif.dll")return "d7d360ddddf05394b6cd1664b1cfba12b1a72ba818b2764fa177250e540a2b1f";
        if(relative=="KOFXI-v06-QR-Order/runtime/QtPlugins/imageformats/qicns.dll")return "95340a6905d2fbfccac5bc3901c21b91910d6515d8cd229dd4b6edc9e5a90c69";
        if(relative=="KOFXI-v06-QR-Order/runtime/QtPlugins/imageformats/qico.dll")return "48517c32e466fae8bee8e8503ad6608d08ed9bed3e64dc3c843056f3834fbf8c";
        if(relative=="KOFXI-v06-QR-Order/runtime/QtPlugins/imageformats/qjpeg.dll")return "6678ebca2b2671e4d592aec75e73ce817f661b964f75426d46d9c20651d3bee3";
        if(relative=="KOFXI-v06-QR-Order/runtime/QtPlugins/imageformats/qsvg.dll")return "baa6f0f3d152d90bdb441692330ec0f2647eff7d54505247b980fd6ff5099fd2";
        if(relative=="KOFXI-v06-QR-Order/runtime/QtPlugins/imageformats/qtga.dll")return "6d2aab349911041ee12bc80475e5f0e23127259713a171637b57267516f61106";
        if(relative=="KOFXI-v06-QR-Order/runtime/QtPlugins/imageformats/qtiff.dll")return "c1e7a032fcca6f5bce62a5509b04123aafaba56bb83e8842b125f7562c9f24e8";
        if(relative=="KOFXI-v06-QR-Order/runtime/QtPlugins/imageformats/qwbmp.dll")return "47e48cbc73a0a59e6040e42e3c05d758d22d2115ffa7247d409cea5da36f3016";
        if(relative=="KOFXI-v06-QR-Order/runtime/QtPlugins/imageformats/qwebp.dll")return "ab9762160d18c16ff5e271e00cd1316cf5e1a5b5179280248d4052a524603203";
        if(relative=="KOFXI-v06-QR-Order/runtime/QtPlugins/networkinformation/qnetworklistmanager.dll")return "928424e0dd2479a26a6d0b9cd66480c689091aec31f2fd443675a07b95bbd4e8";
        if(relative=="KOFXI-v06-QR-Order/runtime/QtPlugins/platforms/qwindows.dll")return "094c3888676ab7610dc6dadc2759d50f09e57b4bd4dcffa47d5e32d525560ec6";
        if(relative=="KOFXI-v06-QR-Order/runtime/QtPlugins/styles/qmodernwindowsstyle.dll")return "ed81d9b80e81400c9303c8c5e2d90e8cca9bf49f374550e1610d2d61c76b684a";
        if(relative=="KOFXI-v06-QR-Order/runtime/QtPlugins/tls/qcertonlybackend.dll")return "5145ddc2fe320dd6a87eae68690389c923dde32111aaa063aae104ad3a83b5df";
        if(relative=="KOFXI-v06-QR-Order/runtime/QtPlugins/tls/qschannelbackend.dll")return "ae3c8b09d0c49dd0c1a979d9c7bd818edce77b2d76c32a3237a95fa7511b0d4f";
        if(relative=="KOFXI-v06-QR-Order/runtime/SDL3.dll")return "6abbb45c6042672e3c10984f13442e3a1f2a484208e390e31e330f4a17d963f2";
        if(relative=="KOFXI-v06-QR-Order/runtime/freetype.dll")return "12d56d90d28358e2532a35ca656ab0bcabdf5712e8c528f92122bcb2554d8557";
        if(relative=="KOFXI-v06-QR-Order/runtime/harfbuzz.dll")return "68aba6547b39425cb70f38bc019134bd15bb547567e11e72de957621f7d8430f";
        if(relative=="KOFXI-v06-QR-Order/runtime/jpeg62.dll")return "955a5374ee116a0d8e596433f94be761439a397508c78c3b3cfe752a7c6a84c3";
        if(relative=="KOFXI-v06-QR-Order/runtime/kddockwidgets-qt6.dll")return "215db206db5648aa3ffb40f9863597126d614f7fb1f132e7d57854a253a96964";
        if(relative=="KOFXI-v06-QR-Order/runtime/libpng16.dll")return "0ab62753f28fdaaca23fc8ace08a10eb9fcba176580507912a7d7e5b6d7a5d73";
        if(relative=="KOFXI-v06-QR-Order/runtime/libsharpyuv.dll")return "bcafc63673099617706727282db190dd8ac95222ae7ddd1f24e77f928cd17b30";
        if(relative=="KOFXI-v06-QR-Order/runtime/libwebp.dll")return "ebb24cfb30b7777dfc74835fdf66a61dc564179289581e3dda0cdc24e4ccd74a";
        if(relative=="KOFXI-v06-QR-Order/runtime/libwebpdemux.dll")return "b94035079f4c70e14b5b136dfa5726f9797d53d485ed5813250a517f0b3c897c";
        if(relative=="KOFXI-v06-QR-Order/runtime/libwebpmux.dll")return "4b286661e6174b7e5650c854e7dbe38b2c365b151bc519155eda9bf0018575a1";
        if(relative=="KOFXI-v06-QR-Order/runtime/lz4.dll")return "9db1094e11b3885ff0bddb9578da825de4a4ce8e64fdef28ab85907f77c7e50d";
        if(relative=="KOFXI-v06-QR-Order/runtime/pcsx2-qt.exe")return "019db3e2f8a2c57fb3074d856ad338e5e59459cc26d61610910eff14d865219c";
        if(relative=="KOFXI-v06-QR-Order/runtime/plutosvg.dll")return "a5a53a4b0b7b25c29a009ca9d908c2f3043a5141986fef528986f8c426f7a3b3";
        if(relative=="KOFXI-v06-QR-Order/runtime/plutovg.dll")return "75ef07cc2af502c893456a835ff075dc6909192f57ad72b75f86fc7001076fe5";
        if(relative=="KOFXI-v06-QR-Order/runtime/shaderc_shared.dll")return "8d911d94c7f8c9dc225e603c10137962f3b81905509a7431b452a2acfccfa0b3";
        if(relative=="KOFXI-v06-QR-Order/runtime/zlib1.dll")return "e507803df1bf52753203fd9452f87ef6049392a7c98096b707f602852dead916";
        if(relative=="KOFXI-v06-QR-Order/runtime/zstd.dll")return "1934105ac93cb47646b4c8a227bc40f60412a0c7b86559f5ee44e2ec69aa9a09";
        if(relative=="MenuBlend.dll")return "a57c0fc30c14df3e2c1f9cc9051368a76dae8cf5a722023919183f95469df752";
        if(relative=="KOFXI-v06-QR-Order/edition-entry.cjs")return "6808637fb8f1bb9cd0f93c976b70d5c7a2d8edc78609b8d413570bf5a18ab5d4";
        if(relative=="KOFXI-v06-QR-Order/live.cjs")return "de1db7af45799c37679d40eb4c2cc56e12830fc709f4ec448ec559b9c170922b";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/qr-edition.cjs")return "da5f401b9265e50cfee24d509b4be53e00b258ea9aee411bb3de71dd48616f09";
        return null;
    }
    static string HistoricalPin(string relative,string current){
        relative=relative.Replace((char)92,'/');
        if(relative=="KOFXI-v06-QR-Order/runtime/resources/GameIndex.yaml")return "5c9f717ea3b4e9456254394bb028b01825f564d33abd22d1d0c111db02fa96c2";
        if(current==P9VC){
            if(relative=="KXI-NOTICES.txt")return "e7a6ca7083b10ee9bc93f7d4a5aef97e67814158fc283bfaae6f9efef7279772";
            if(relative=="order-pin.json")return "6a46788dd1bc881586092fd2a8d1747d25b75f8b3b657ab350d805ee061a5138";
            if(relative=="KOFXI-v06-QR-Order/manifest.json")return "bb5bcc4e8abb6509b7a78211a6985e03c081a734f9f378f2a1dc78f431a4bb8e";
            return null;
        }
        if(current==P9EE){
            if(relative=="KXI-NOTICES.txt")return "5445f26701acb70b61d461a34b62c673dd6486f48758a021c6f6be07873bbbb5";
            if(relative=="order-pin.json")return "aa93bfa372fc85822a855481e68d4583826d2a9548732a85d9e8a437e03654b7";
            if(relative=="KOFXI-v06-QR-Order/manifest.json")return "6761487ceaba679322f2654f36ee27952e970c9e480e78c9b1a7e20e22c582a6";
            return null;
        }
        if(relative.StartsWith("Engine/"))return null;
        if(current!=IconRelease){var old=LegacyPin(relative,current);if(old!=null)return old;}
        if(relative=="KXI-NOTICES.txt") return "5b43d50a7dac1c841f996a3a1a69cab5b97c18bcb87133e83a36c002c7c62870";
        if(relative=="order-pin.json") return "33ed3471bfdfa606d6496dd10f7aceddc5169ac86b50e58a1cbcf943b98d7adb";
        if(relative=="KOFXI-v06-QR-Order/manifest.json") return "9644396038736f3ba321b87ee7760771a0a52f4be9c936071e03edb4f35662ed";
        if(relative=="KOFXI-v06-QR-Order/live.cjs") return "694f15ebe785c161f3606eb3be36f026f63de6f1bfd6dde15c5e818d9fcceb99";
        if(relative=="KOFXI-v06-QR-Order/live-display.cjs") return "bd3092513625b33a265ca35e4f2ed75ff11a365b62b92e6bdebc51a413a28f10";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/local_pad.cjs") return "03b6dc7bb956d910a6a6e616d9724862dc533f86b38da3980473c27dc95120cf";
        return null;
    }
    static string LegacyPin(string relative,string current){
        relative=relative.Replace((char)92,'/');
        if(current==SplitRelease){
            if(relative=="KXI-NOTICES.txt")return "7402a9ffe7399820ee26e439620e5896fa5a88e2f014da5f24c4f1be015627cc";
            if(relative=="order-pin.json")return "2a6518eacefb838ec6e27027cc539cdd4b94a82780d2e5fea1bd873aaf7791a7";
            if(relative=="KOFXI-v06-QR-Order/manifest.json")return "c4f79a101291ab51671368280299b90d117d448b88feaf0d5c35e645e751434c";
            if(relative=="KOFXI-v06-QR-Order/runtime/pcsx2-qt.exe")return "6e3e5ed2590485deb90749d10c3e7f49cfe0bdeebdd404ea1e7feebc2ae59af9";
            if(relative=="KOFXI-v06-QR-Order/pad60-v1/qr-edition.cjs")return "4efdfdac61e5e7d53cb9b788ebaddc956cb1ffb85b5b0d2653bd019065fd35c8";
            if(relative=="KOFXI-v06-QR-Order/edition-entry.cjs")return "b67460b47972032eaf2bc8c9f7db8ff66af41812b1cfc1d69930c3673c691716";
            if(relative=="KOFXI-v06-QR-Order/live.cjs")return "e6435bd4005a6a7251d01082fc1f13a0d06c493fa5e94e1c12d4b775e9570ed8";
            return null;
        }
        if(current==ReleaseThree || current==MessageRelease){
            if(relative=="KXI-NOTICES.txt")return "7402a9ffe7399820ee26e439620e5896fa5a88e2f014da5f24c4f1be015627cc";
            if(relative=="KOFXI-v06-QR-Order/runtime/pcsx2-qt.exe")return "6e3e5ed2590485deb90749d10c3e7f49cfe0bdeebdd404ea1e7feebc2ae59af9";
            if(relative=="KOFXI-v06-QR-Order/edition-entry.cjs")return "b67460b47972032eaf2bc8c9f7db8ff66af41812b1cfc1d69930c3673c691716";
            if(relative=="KOFXI-v06-QR-Order/pad60-v1/qr-edition.cjs")return "505b1d701aa8ba5ce5c0b90bad817a057b6ddccf2e173d449ff4e88b0d4ce190";
            if(relative=="KOFXI-v06-QR-Order/pad60-v1/probe-live.cjs")return "5feacef915ad44d747e390ebeba58417fbe4205bfb4440bcb1595f83059fe1c1";
            if(relative=="KOFXI-v06-QR-Order/pad60-v1/speed-battle-live.cjs")return "867fa25f5a62981f3167473892ddc693ffc559ab0b57c5e8e33bb076de35c841";
            if(relative=="KOFXI-v06-QR-Order/live.cjs")return "2546985c92b252f1081b8ed662d7b3033ed22e0e794bb0f175846523ce5d8cad";
            if(relative=="KOFXI-v06-QR-Order/manifest.json")return "a6c94c029eb2493f7f21146c71b3077cd0754db314ff655041663ffcea21a4a3";
            if(relative=="order-pin.json")return "71ef72a084de55ce65980841d2f274bd055385cdbc40fc9481b6369478f01715";
            return null;
        }
        if(current!=ReleaseTwo){if(IsNewFile(relative))return null;var old=PriorOne(relative,current);if(old!=null)return old;}
@@PIN_UPDATES@@
        return null;
    }
    static string PriorOne(string relative,string current){
        relative=relative.Replace((char)92,'/');
        if(current!=ReleaseOne){var old=PriorRc(relative,current);if(old!=null)return old;}
        if(relative=="KOFXI-v06-QR-Order/runtime/pcsx2-qt.exe")return "542e81e4be91c1229f6e905df21ce524d2e54e342d5d8ef49c07fbeaa6f61727";
        if(relative=="KOFXI-v06-QR-Order/edition-entry.cjs")return "87f6cdcd1d519aad0f4011acd7301c3053e4d87f78a8175ddb36881d5b284d38";
        if(relative=="KOFXI-v06-QR-Order/live.cjs")return "18f5b4f057a585791bcb84f53b8bace2e692fff40381d94d91ddce32ca9a4195";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/qr-edition.cjs")return "bbc0dcb0101a86c678aad8b925e90823916cfcf031ec25f080abc30af92b31f3";
        if(relative=="KOFXI-v06-QR-Order/runtime/resources/patches.zip")return "0955ba95dac0789c0dea0afb7413da1d5099b3c56ce5e0173b14a61e047ac3c4";
        if(relative=="KOFXI-v06-QR-Order/manifest.json")return "1caa811fec917372e9aed696b71278c322838b1a5447469ab6702ca56b8760bd";
        if(relative=="order-pin.json")return "8df234c20b5c44e4eaa174e2f6be83d04d3bb50735eaddbe3c0c5b211d87de4e";
        return null;
    }
    static string PriorRc(string relative,string current){
        relative=relative.Replace((char)92,'/');
        if(current!=RcParent){var older=PriorOz(relative,current);if(older!=null)return older;}
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/live-match.cjs")return "66515b70494bca1084a9dc893ddfdee9f90e75aac4af0b32603cc9997b313766";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/local_pad.cjs")return "2c4ff4ad85cdd0ada79398cf6dc9fc17c800e8fc212e0773ed93245ff04a2efe";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/pair-live.cjs")return "5ec07fc48f5f9231d7ef81a244ae07a7aac2342605c662cc878f9fe23857cf22";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/probe-live.cjs")return "b241fabf66acda88019f15a86f75d6345cfdad2eb306a241f4772238a2d851b8";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/speed-battle-live.cjs")return "a32da40638d5b42ea706bb8ac21d59497df579b7030accff673cecd8a1e6cf66";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/read_winmm_pad.ps1")return "25b2224e68f8fe8f558114879170b1851e3b302e6a402ff5d56aa384ea67434c";
        if(relative=="KOFXI-v06-QR-Order/manifest.json")return "699315c1dc749d15dc7c9492c7e556b95e61f45d664c17c2df23ef5f757d5609";
        if(relative=="order-pin.json")return "4c646e950b762d1e996ebc51c8e854cca1a93b72c089dc22629543118ac2a10e";
        return null;
    }
    static string PriorOz(string relative,string current){
        relative=relative.Replace((char)92,'/');
        if(current!=ReadyParent){var older=PriorSession(relative,current);if(older!=null)return older;}
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/live-control.cjs")return "00eb69701ce7f15bd06c7152e3d628b946786e8311ea10a91c08106089d44b8f";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/pair-live.cjs")return "6b98ff9c51e972989f28fadbc4e9f47aaa49bea30fca721615855bd3be6a9102";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/probe-live.cjs")return "8ff2cda8d064df75ea273d92d67d0cf45ecb41fedf65f2406ee7ed34b2bd4213";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/match-history.cjs")return "449626260deb0a96a37aa9acff12cb29ad531493a6278ebe609864ea1bee1c0c";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/cold-entry.cjs")return "734b848ad38a17082d0fc76af44721f11c5e81f1cd494b91b3beae52692b3848";
        if(relative=="KOFXI-v06-QR-Order/manifest.json")return "f0713aa566b01f0a0007896db972b9f45de61623f04b8aa2b2fc50c4e333e525";
        if(relative=="order-pin.json")return "44806dff4b678dfd76ad698e18d4171f473a6854964a10f461bb269ccc143c1e";
        return null;
    }
    static string PriorSession(string relative,string current){
        relative=relative.Replace((char)92,'/');
        if(current!=SessionParent){var older=PriorLoad(relative,current);if(older!=null)return older;}
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/battle-udp.cjs")return "bf1adbad99d00b58b6907432e895511311a3e54db13d02631e69fb06f297f5b7";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/free-menu.cjs")return "578a12f5a509cdd3b9fd91a4aeeb3c4e85e479981631a900ede18d148f1a250e";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/live-control.cjs")return "fd10a31246ee613a5d154706c984ce1fbfdd07f74d5fbe84d9dd3f375e07cc35";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/live-match.cjs")return "a1b4cb17a9ad0e53445a539434bf440103ecf9163c685b0eb585168d2672f7f0";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/manual-menu.cjs")return "d9dcb48a1300c7428d299136a58fbaf248459a9ad0d932490e4c4703dd8cf339";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/pair-live.cjs")return "877e856385b25198448ac3feb43903aa50ed8d3341b92e5bd226927cfdbd8950";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/probe-live.cjs")return "6e81dfc49ecb67408729ad29107131ab927535005a1433d3aeceb75be975bc43";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/qr-rematch.cjs")return "7692827d10e2a23534251148bb3df7918b9cfe2d92ff727bd2f154c03c2a2f3d";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/speed-battle-live.cjs")return "2e04509698e97ba594681abd9e14294f1a43f41dc065254059c130c108f18341";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/match-history.cjs")return "c218cfa4e0a051fe4b8e3f40d1549912f2c07b4d404ff96f0a82d73405ea1161";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/failure.cjs")return "b05e0631da8c2f72647eec93aa6377813a2ec4fefb3735d0fd08f473d5d9d427";
        if(relative=="KOFXI-v06-QR-Order/manifest.json")return "548146b29bb0ebe02c9148641e553f1e4017281e424b87c942478628bb70835d";
        if(relative=="order-pin.json")return "cb3959cbc182686117b6fb33fbe77b42ffec2bba2704505bb861d0a649a7af66";
        return null;
    }
    static string PriorLoad(string relative,string current){
        relative=relative.Replace((char)92,'/');
        if(current!=LoadParent){var older=PriorFd(relative,current);if(older!=null)return older;}
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/free-menu.cjs")return "5bef9107baa3f21e4cd8e875ed2da1862ce15ddeb9cd0d18dfcdd600f12bfe85";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/rematch-sync.cjs")return "8a4f1510f418ada57cd6134b9f12ae6e073367f20a9dee5fa11077fa67e40b71";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/speed-battle-live.cjs")return "6eb1a6d6f6fdaf3d43b4e4415ddeabac8cbc2c37430fc951cfc417778e45be9e";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/opening-sync.cjs")return "d7f400231fa36c621b18384a22400496e3191c35e9b41a43d627ad4aaecb0046";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/personal-options.cjs")return "0c80625a25eef4df454c32a8ed6d85a9cb759e8cb6a8a675df95f2c282012ad1";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/vs-room-v1.cjs")return "9c7487d90636be73392a3fdcd7e882e64ecfcc9c6c1296aaea99a966ad1ad068";
        if(relative=="KOFXI-v06-QR-Order/manifest.json")return "dd48f9bd0695f33d553272a4c5749edac6d48f6f02271b221e4806f10a0ceabf";
        if(relative=="order-pin.json")return "7b020d14c316ed93b3a918f21025f8bd7c3514358828a34420c2c033677ed6d6";
        return null;
    }
    static string PriorFd(string relative,string current){
        relative=relative.Replace((char)92,'/');
            if(relative=="KOFXI-v06-QR-Order/pad60-v1/free-menu.cjs")return "7208f3dcb39217de6053bd6bbc3d955312fe6cfc11f49866ab301b22be2c08f9";
        if(current==PaceGui || current==IceParent){
            if(relative=="KOFXI-v06-QR-Order/pad60-v1/loader.cjs")return "223267e18050479ae9351a4230bfce6d0bf9ed9c6d463cefe483af2968074bea";
            if(relative=="KOFXI-v06-QR-Order/manifest.json")return "68f654ae7b1035420bc9be44ce72c91591db8a76c0c7c2caf9bada6199342d0f";
            if(relative=="order-pin.json")return "3f5ab7cd52e99c0865b1be4c41541ff8c1d6ca13f60314644b95f360382b75bf";
            return null;
        }
            if((current==JoinBase||current==GainGui||current==OfferGui)&&relative=="KOFXI-v06-QR-Order/pad60-v1/loader.cjs")return "223267e18050479ae9351a4230bfce6d0bf9ed9c6d463cefe483af2968074bea";
        if(current==JoinBase || current==GainGui || current==OfferGui){
            relative=relative.Replace((char)92,'/');
            if(relative=="KOFXI-v06-QR-Order/runtime/pcsx2-qt.exe")return "788b0ebebdcb8e2489ac012b435e4e39127aa3a6d0e8a11ccaab9a432f08a7d6";
            if(relative=="KOFXI-v06-QR-Order/pad60-v1/probe-live.cjs")return "a00774d7f9e509d91afc61f48bde712fb9edcbdb57df3e3e42c2e4bdaff3b3e4";
            if(relative=="KOFXI-v06-QR-Order/pad60-v1/qr-edition.cjs")return "e90293b0ef1b26b7940f7d00a4e272bd4e91b67dcc5008a120d42923a0dc84b0";
            if(relative=="KOFXI-v06-QR-Order/pad60-v1/speed-battle-live.cjs")return "ea3e4323f11a6fa1ea98e5671d68333c69b23f9e166b4ed2c197f57ae3ba3176";
            if(relative=="KOFXI-v06-QR-Order/live.cjs")return "eeade9a2ff9a04da464110fb54451c1e0b71b4bcca361c559f789a90623dafa8";
            if(relative=="KOFXI-v06-QR-Order/edition-entry.cjs")return "d479c03c11f556d3f52a0ddfe835c5974ff1d70cd713cd545821306030f38803";
            if(relative=="KOFXI-v06-QR-Order/manifest.json")return "a6bc5e5730be5a1cabde5c5be9c9bc96460fee1a03bc80bb3018944709e43b0a";
            if(relative=="order-pin.json")return "687d23f81d8d5bb1c5076880a5bd7a8072c694856da570d8be0c2952f12bc555";
            return null;
        }
        relative=relative.Replace((char)92,'/');
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/speed-battle-live.cjs")return "ea3e4323f11a6fa1ea98e5671d68333c69b23f9e166b4ed2c197f57ae3ba3176";
        if(current!=QuickGui && relative=="KOFXI-v06-QR-Order/pad60-v1/pair-live.cjs")return "64aa1334158a26d943d7040c161e26bdf6f22fb13b325050e03d48a8dbf6310d";
        if(relative=="KOFXI-v06-QR-Order/runtime/pcsx2-qt.exe")return "0d33d98998adf851461e8e1e91f79ab22d23eb0a8d8fb5f097dddb128990defb";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/directions.cjs")return "5f2353e53d044c4a4334268bd1024fbe21844fc1e3a382f166607be97819ca5c";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/loader.cjs")return "c120d196a1dc86c1276454976194f3e63955bee119d7b9fa44d0532b6668d0e7";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/probe-live.cjs")return "8e9e4545f60f70454b19995fccfd344440886f08256a8e68815ad9eb18739c30";
        if(relative=="KOFXI-v06-QR-Order/pad60-v1/qr-edition.cjs")return "d260b4cea7ae759c1629c73311140a38abb2dbc971bba4a77fa632347f542018";
        if(relative=="KOFXI-v06-QR-Order/live.cjs")return "d7711cdf27527a305edb9d0b7083b9f0ed87f02ab0b310dbada0e08ae77369c1";
        if(relative=="KOFXI-v06-QR-Order/edition-entry.cjs")return "1f4acca4c5fec62875a4c76b5be390c0c4c52722ada968eb44090072b3f82c38";
        if(relative=="KOFXI-v06-QR-Order/manifest.json" && current==QuickGui)return "fb148f08094eda67d7ad9c2bc23ccde2d58b78e8c68d3cfedc3285f3e5800bfb";
        if(relative=="order-pin.json" && current==QuickGui)return "67f16ed7da235f7886d7fb164e05ad06fa0ccf63a1dab29b2a2392ec3613090c";
        if(relative=="KOFXI-v06-QR-Order/manifest.json")return "7e346eba01fc116ca824ab64794e66edb84458d10273d699ef33f76f91504eea";
        if(relative=="order-pin.json")return "2be7b8296d4a93af866fdb3d6e90ef61308787d89807c58c7f8cd5b2d20839b4";
        return null;
    }
    static void Safe(string path) {
        for(var part=Path.GetFullPath(path);part!=null;part=Path.GetDirectoryName(part))
            if((File.GetAttributes(part)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("link");
    }
    static string Digest(string path){
        using(var f=File.OpenRead(path))
        using(var h=System.Security.Cryptography.SHA256.Create())
            return BitConverter.ToString(h.ComputeHash(f)).Replace("-","").ToLowerInvariant();
    }
    static void Idle(string dest){
        foreach(var name in new[]{"KOF XI Direct Menu","pcsx2-qt"})
            foreach(var proc in System.Diagnostics.Process.GetProcessesByName(name))
            using(proc){
                if(proc.MainModule.FileName.StartsWith(dest+"\\",StringComparison.OrdinalIgnoreCase))
                    throw new IOException("busy");
            }
    }
    internal static int Maintain(string source,string dest,bool update,Action post){
        stage="files"; Local(dest);Safe(dest);Safe(source);
        if(dest.Length<=3 || dest.StartsWith(source+"\\",StringComparison.OrdinalIgnoreCase) ||
            source.StartsWith(dest+"\\",StringComparison.OrdinalIgnoreCase))throw new IOException("location");
        F.Verify(source);F.Check(Path.Combine(source,F.Menu),GuiDigest);
        var owned=F.Catalog();owned.Add(F.Menu,GuiDigest);F.Walk(dest,"",owned);
        var config=Path.Combine(dest,"settings.xml");
        Portable.Read(config,false);
        string[] user=LocalEdition.Deferred(dest)?new[]{config,LocalEdition.Marker(dest)}:new[]{config,LocalEdition.Source(dest),LocalEdition.Paths(dest)};
        var privatePins=new System.Collections.Generic.Dictionary<string,string>();
        foreach(var path in user){Safe(path);privatePins.Add(path,Digest(path));}
        string menu=Path.Combine(dest,F.Menu);
        var current=File.Exists(menu)?Digest(menu):null;
        if(update && current==GuiDigest){F.Verify(dest);F.Check(Path.Combine(dest,"build.id"),IdentityHash());return 0;}
        if(update && current!=CacheOne && current!=BetaOne && current!=GH12 && current!=VC26M && current!=VC26L && current!=VC26W && current!=P9VC && current!=P9EE && current!=IconRelease && current!=SplitRelease && current!=MessageRelease && current!=ReleaseThree && current!=ReleaseTwo && current!=ReleaseOne && current!=RcParent && current!=ReadyParent && current!=SessionParent && current!=LoadParent && current!=IceParent && current!=PaceGui && current!=GainGui && current!=OfferGui && current!=JoinBase && current!=QuickGui && current!=PreviousGui && current!=LastRelease)throw new InvalidDataException("unsupported upgrade");
        if(!update && current!=GuiDigest){
            // A missing/damaged GUI needs an independent installation identity.
            F.Check(Path.Combine(dest,"build.id"),IdentityHash());
        }
        var changes=new System.Collections.Generic.List<string>();
        var original=new System.Collections.Generic.Dictionary<string,string>();
        foreach(var item in owned){
            var target=Path.Combine(dest,item.Key);
            if(item.Key.Replace((char)92,'/').StartsWith("Engine/")&&!Directory.Exists(Path.GetDirectoryName(target)))Safe(dest);else Safe(Path.GetDirectoryName(target));
            var old=File.Exists(target)?Digest(target):null;
            if(update && PriorPin(item.Key,current)!=null){
                if(old!=PriorPin(item.Key,current))throw new InvalidDataException("previous file mismatch");
            }
            if(old==item.Value)continue;
            if(update && item.Key!=F.Menu && PriorPin(item.Key,current)==null && !(old==null && IsNewFile(item.Key)))throw new InvalidDataException("previous release mismatch");
            original.Add(item.Key,old);changes.Add(item.Key);
        }
        if(changes.Count==0)return 0;
        RequireRuntimeTerms(source);
        Idle(dest);
        string dir=Path.Combine(Directory.GetParent(dest).FullName,".kxi-recovery-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);Safe(dir);
        var applied=new System.Collections.Generic.Stack<string>();
        string marker=Path.Combine(dest,"build.id");
        bool addMarker=!File.Exists(marker);
        if(!addMarker){
            Safe(marker);
            if(update && (current==CacheOne || current==BetaOne || current==GH12 || current==VC26M || current==VC26L || current==VC26W || current==P9VC || current==P9EE || current==IconRelease || current==SplitRelease || current==MessageRelease || current==ReleaseThree || current==ReleaseTwo || current==ReleaseOne || current==RcParent || current==ReadyParent || current==SessionParent || current==LoadParent || current==IceParent || current==PaceGui || current==GainGui || current==OfferGui || current==JoinBase || current==LastRelease || current==QuickGui || current==PreviousGui)){
                const string oldMarker="f4044ff7ca1ad8ac2949cabbe0f6b6e0eba860ba41aeb2f4532191aa50cf33df";
                var validatedMarker=current==CacheOne?"cf1177a507133506e4e821762ed0a3eee6e7cb5b1e60310f678732afb3ba16e3":current==BetaOne?"816f551ec057310f3efcefbd7693a890a4d37d3061241a7a625c657e0f00bd48":current==GH12?"eb243e7bd4a7baecc1720f99e4cc03645f600be9466a586ffd0a37d67217dcf8":current==VC26M?"c08d328795b72154bb38c27fe2af3624dc78c98ef8b967d09d0d6cd1887314fd":current==VC26L?"de47ac40d4feaedb3a4d0e71047233db8048b31ca48593a8959a3bc0aa207c93":current==VC26W?"e00a5f3ef4c24a161bfff9495298c2717822b152be409881db8bdefaebd85605":current==P9VC?"d44b774fbade69ae3ea6cf8ae592ec88215386981534746c2e6b5bb06ce47338":current==P9EE?"74dbca44a158e37a771b11f4f4b61dbad246f9c6abcdd2446a77955c0980949c":current==IconRelease?"1f6b1f7d78a6e3b41c40f1603c7b2ab6bfc5be012761b55fd6a555817598eabe":current==SplitRelease?"1d228f8aa6da66e6d6881695b657cd0133765f6d0664978e47782f38d610a4aa":current==MessageRelease?"7282f0bd5c42f0502cd76439138ca4c8386a86777ab04927c510e574ae4f79f2":current==ReleaseThree?"01ec8cee21a0b9af242ba90271508e06cbc415c8a3154da688ae6fa9676aad18":current==ReleaseTwo?"d07aa766c3dbaa4770c223440538445cc4ef2d348e5df4677e96b9a8ca9a6847":current==ReleaseOne?"f6ad1f401dbf260d48f4c6385759e93c4e9f4690fd061a4a1168da9caa29cff4":current==RcParent?"e733215827379d0aa402bb4fb6ceff1cd8880d209e9204f31124d57fff95fb5a":current==ReadyParent?"8dc43ca9f80ecb0d11b4123d5b4cab24ea404baee28f6606fd688317b8158765":current==SessionParent?"6fd8a5da9606f9c91e59323fe4b09de50a6ac5c42c7b7d6130e510431ed1a3f7":current==LoadParent?"ef38a4132454fba1816ea5e860417cb89961e043fcfa8e16a25f84dd4c04035b":current==IceParent?"cb8cc68b15628f17da90f8ee48a5df2e7e7a60f767e175c0fcfb282e6a9114dd":current==PaceGui?"0c219e3067e9b0398929e85864b6a7f516995a931bbdbbf147eeae9d6eed8b16":current==GainGui?"c096f276376f9370c2a61cf4b043f1632fa310840f083f5c050d28577e1bf179":current==OfferGui?"8661a75250898eda709c9debd689cce060578aade4cb3f9aa5124cb22d411eef":current==JoinBase?"4af748ae1b4082c5e1a3dfcfebb4dc943a381e16f29bd80ffdeaf024478db090":current==LastRelease?oldMarker:(current==QuickGui?"2f640ccabe3a8efb2ae292f84348f04a7e221015f03048b750bb7b9f564a2a80":"bfb70a08c1a21e0e5db4ae5208f26b82a770978afde9d54b906b6260dcd00186");F.Check(marker,validatedMarker);owned.Add("build.id",IdentityHash());
                changes.Add("build.id");original.Add("build.id",validatedMarker);
            }else F.Check(marker,IdentityHash());
        }
        foreach(var key in changes){
            string stageFile=Path.Combine(dir,"next",key);
            Directory.CreateDirectory(Path.GetDirectoryName(stageFile));
            if(key=="build.id")Write(stageFile,GuiDigest);else File.Copy(Path.Combine(source,key),stageFile,false);
            F.Check(stageFile,owned[key]);
        }
        Write(Path.Combine(dir,"plan.json"),new JavaScriptSerializer().Serialize(original));
        try{
            foreach(var key in changes){
                string target=Path.Combine(dest,key),next=Path.Combine(dir,"next",key),prior=Path.Combine(dir,"before",key);
                Directory.CreateDirectory(Path.GetDirectoryName(prior));
                if(key.Replace((char)92,'/').StartsWith("Engine/")){Safe(dest);Directory.CreateDirectory(Path.GetDirectoryName(target));}
                Safe(Path.GetDirectoryName(target));F.Check(next,owned[key]);
                if(original[key]==null)File.Move(next,target);
                else{Safe(target);F.Check(target,original[key]);File.Replace(next,target,prior);}
                applied.Push(key);F.Check(target,owned[key]);
            }
            F.Verify(dest);F.Check(menu,GuiDigest);
            foreach(var pair in privatePins)F.Check(pair.Key,pair.Value);
            if(post!=null)post();
            if(addMarker)Write(marker,GuiDigest);
            return changes.Count;
        }catch(Exception first){
            var errors=new System.Collections.Generic.List<Exception>{first};
            foreach(var key in applied)try{
                var target=Path.Combine(dest,key);var saved=Path.Combine(dir,"failed",key);
                Directory.CreateDirectory(Path.GetDirectoryName(saved));F.Check(target,owned[key]);
                if(original[key]==null)File.Move(target,saved);
                else{
                    var prior=Path.Combine(dir,"before",key);F.Check(prior,original[key]);
                    File.Replace(prior,target,saved);F.Check(target,original[key]);
                }
            }catch(Exception err){errors.Add(err);}
            if(errors.Count>1)throw new AggregateException(errors);
            throw;
        }
    }
    static string IdentityHash(){
        using(var h=System.Security.Cryptography.SHA256.Create())
            return BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(GuiDigest))).Replace("-","").ToLowerInvariant();
    }
    [System.Runtime.InteropServices.DllImport("kernel32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]
    static extern Microsoft.Win32.SafeHandles.SafeFileHandle CreateFileW(string name,uint access,uint share,IntPtr sa,uint disposition,uint flags,IntPtr template);
    static long required;
    static string Suggest(string parent,string leaf){
        try{
            if(String.IsNullOrWhiteSpace(parent)||!Directory.Exists(parent)||Directory.GetParent(parent)==null)return null;
            Local(parent);Safe(parent);
            string dest=Path.Combine(parent,leaf);
            if(File.Exists(dest)||Directory.Exists(dest)||File.Exists(Path.Combine(parent,F.Menu))||
                File.Exists(Path.Combine(parent,"settings.xml"))||
                Encoding.UTF8.GetByteCount(Path.Combine(dest,F.Folder,@"runs\A-XXXXXX\probe.elf"))>142)return null;
            var drive=new DriveInfo(Path.GetPathRoot(parent));
            if(drive.DriveType!=DriveType.Fixed ||drive.AvailableFreeSpace<required)return null;
            // FILE_ADD_SUBDIRECTORY, OPEN_EXISTING. This check never creates a probe file.
            using(var h=CreateFileW(parent,4,7,IntPtr.Zero,3,0x02000000,IntPtr.Zero))
                return h.IsInvalid?null:dest;
        }catch(Exception){return null;}
    }
    static bool RepairPrompt(string source,out string dest){
        required= new FileInfo(Path.Combine(source,F.Menu)).Length+2097152L;
        foreach(var entry in F.Catalog().Keys)required+=new FileInfo(Path.Combine(source,entry)).Length+4096L;
        var leaf="KXI-"+Guid.NewGuid().ToString("N").Substring(0,6);
        var near=Directory.GetParent(F.Root.TrimEnd('\\'));
        dest=Suggest(near==null?null:near.FullName,leaf) ??
            Suggest(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),leaf) ??
            Suggest(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),leaf);
        bool update;
        using(var form=new Form{Text="KOF XI Online v0.6.0-beta.1",AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,
            StartPosition=FormStartPosition.CenterScreen,FormBorderStyle=FormBorderStyle.FixedDialog,MinimizeBox=false,MaximizeBox=false}){
            var row=new FlowLayoutPanel{AutoSize=true,Padding=new Padding(10),WrapContents=false};
            var install=new Button{AutoSize=true,Text=F.T("New install","新規インストール","새로 설치"),DialogResult=DialogResult.OK,Enabled=dest!=null};
            row.Controls.Add(install);
            var change=new Button{AutoSize=true,Text=F.T("Change location…","保存先を変更…","위치 변경…")};
            row.Controls.Add(change);
            row.Controls.Add(new Button{AutoSize=true,Text=F.T("Update installation","インストールを更新","기존 설치 업데이트"),DialogResult=DialogResult.Yes});
            row.Controls.Add(new Button{AutoSize=true,Text=F.T("Repair files","ファイル修復","파일 복구"),DialogResult=DialogResult.Retry});
            var panel=new FlowLayoutPanel{AutoSize=true,FlowDirection=FlowDirection.TopDown,WrapContents=false};
            var path=new Label{AutoSize=true,MaximumSize=new System.Drawing.Size(520,0),Margin=new Padding(14,14,14,2),UseMnemonic=false};
            var proposed=dest;
            Action show=delegate{
                path.Text=proposed==null?F.T("Choose a location for the new installation.","保存先を選択してください。","새 설치 위치를 선택하세요."):
                    F.T("New installation folder","新規インストール先","새 설치 폴더")+"\r\n"+proposed;
                install.Enabled=proposed!=null;
            };
            change.Click+=delegate{
                using(var picker=new FolderBrowserDialog{Description=F.T("Choose a parent folder","親フォルダーを選択","상위 폴더 선택")}){
                    if(picker.ShowDialog(form)!=DialogResult.OK)return;
                    var next=Suggest(picker.SelectedPath,leaf);
                    if(next==null){MessageBox.Show(form,F.T("Choose a short, writable local folder outside existing installations with enough free space.","十分な空き容量の書き込み可能な短い別の場所を選択してください。","기존 설치본 밖에서 쓰기 가능한 짧은 로컬 경로를 선택하세요. 충분한 여유 공간이 필요합니다."));return;}
                    proposed=next;show();
                }
            };
            var languages=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList, Width=155};
            languages.Items.AddRange(Messages.Names);
            languages.SelectedIndex=Math.Max(0,Array.IndexOf(Messages.Codes,F.Language));
            languages.SelectedIndexChanged+=delegate{if(languages.SelectedIndex>=0){explicitLanguage=true;F.Language=Messages.Codes[languages.SelectedIndex];show();}};
            var languageRow=new FlowLayoutPanel{AutoSize=true,Padding=new Padding(10,6,10,0),WrapContents=false};
            languageRow.Controls.Add(new Label{Text="Message Language",AutoSize=true,Margin=new Padding(3,6,8,3)});
            languageRow.Controls.Add(languages);
            panel.Controls.Add(languageRow);
            show();panel.Controls.Add(path);panel.Controls.Add(row);form.Controls.Add(panel);
            form.AcceptButton=install;
            var action=form.ShowDialog();
            if(action==DialogResult.OK && proposed!=null){dest=proposed;return false;}
            if(action!=DialogResult.Retry&&action!=DialogResult.Yes)throw new OperationCanceledException();
            update=action==DialogResult.Yes;
        }
        using(var folder=new FolderBrowserDialog{ShowNewFolderButton=false,Description=F.T("Close the game and launcher. Select the installation.","終了してインストール先を選択してください。","게임과 런처를 닫고 설치 폴더를 선택하세요.")}){
            if(folder.ShowDialog()!=DialogResult.OK)throw new OperationCanceledException();
            if(MessageBox.Show(F.T("Apply verified files here? Originals are backed up beside this folder.","元ファイルを退避して適用しますか？","원본을 상위 폴더에 백업하고 검증된 파일을 적용할까요?")+"\n"+folder.SelectedPath,"KOF XI Online",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)throw new OperationCanceledException();
            MessageBox.Show(F.T("Files changed · ","変更数 · ","적용 파일 수 · ")+Maintain(source,folder.SelectedPath,update,null));
        }
        return true;
    }


    static bool explicitLanguage;
    [STAThread]
    static int Main()
    {
        Application.EnableVisualStyles();
        try{
            var src=Path.Combine(F.Root,"payload");
            F.Verify(src);F.Check(Path.Combine(src,F.Menu),GuiDigest);
            string dest;if(RepairPrompt(src,out dest))return 0;
            stage="node";
            // Node is required by the online preflight, not for editing personal settings.
            {
                var parent=Path.GetDirectoryName(dest);
                if(Suggest(parent,Path.GetFileName(dest))!=dest)throw new IOException("destination");
                Found choice;
                try{Cursor.Current=Cursors.WaitCursor;choice=Choose(parent);}finally{Cursor.Current=Cursors.Default;}
                if(choice.Profile!=null)F.Check(choice.Profile,choice.Pin);
                choice.Online=Install(src,dest,choice.Menu,choice.Online,choice.Bios,choice.Display,choice.Profile);
                MessageBox.Show((choice.Menu==null?Messages.Current(LocalEdition.Pending)+"\n":String.IsNullOrEmpty(choice.Online)?Messages.Current(LocalEdition.Missing)+"\n":"")+F.T("Installed. Open this file:","インストール完了。起動ファイル","설치 완료. 아래 파일을 실행하세요.")+"\n"+Path.Combine(dest,F.Menu)+HostChecks.Warning(dest));
            }
            return 0;
        }catch(OperationCanceledException){return 1;}
        catch(Exception e){if(stage.StartsWith("QR-",StringComparison.Ordinal)){
            MessageBox.Show(QFailure(stage),"KOF XI Online");return 2;}
            MessageBox.Show(F.Hint(stage)+"\n"+stage+" · "+Messages.Detail(e),"KOF XI Online");return 2;}
    }
}



// SPDX-License-Identifier: GPL-3.0-or-later
internal static partial class InstallPlay
{
    private static string PortableTermsHash(string body)
    {
        using(var stream = new MemoryStream(Encoding.UTF8.GetBytes(body),false))
            return F.Hash(stream);
    }

    private static void RequireRuntimeTerms(string source)
    {
        const string file = "KXI-NOTICES.txt";
        var path = Path.Combine(source, file);
        // Read the same bytes that were authenticated, with writes excluded.
        string text;
        using (var lockFile = File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
            F.Check(path, F.Catalog()[file]);
            using (var reader = new StreamReader(lockFile, new UTF8Encoding(false,true)))
                text = reader.ReadToEnd();
        }
        int split = text.IndexOf("===== KXI LIBRARIES", StringComparison.Ordinal);
        if (split <= 0 || !text.StartsWith("KXI CRT TERMS 1.2 ",StringComparison.Ordinal))
            throw new InvalidDataException(file);
        var contract = text.Substring(0,split).TrimEnd('\r','\n');
        var hash = PortableTermsHash(contract);
        if (hash != "4c46f4e8a20d5497e3c0100cdeda7f08cafa1b59f5e6949c431d59d0a5bb3420") throw new InvalidDataException(file);
        var display = "CRT 1.2 / SHA-256 " + hash + "\r\n\r\n" + contract;
        var prompts = new [] {
            "Review the terms for five Microsoft runtime DLLs only. Decline or close to cancel. Other software retains its own licenses.",
            "Microsoft 런타임 DLL 5개에만 적용되는 조건입니다. 거절하거나 창을 닫으면 취소됩니다. 다른 소프트웨어의 라이선스는 유지됩니다.",
            "Microsoft ランタイム DLL 5本のみが対象です。拒否または閉じると中止します。他のライセンスは変わりません。",
            "条款仅适用于五个 Microsoft 运行库 DLL。拒绝或关闭即取消。其他软件的许可不变。",
            "條款僅適用於五個 Microsoft 執行階段 DLL。拒絕或關閉即取消。其他軟體的授權不變。"
        };
        using(var form = new Form {Name="RuntimeConsent",Text="KOF XI Online · Microsoft Visual C++",
            StartPosition=FormStartPosition.CenterScreen, AutoScaleMode=AutoScaleMode.Dpi,
            ClientSize=new System.Drawing.Size(680,470), MinimizeBox=false}){
            var view=new TextBox {Name="Terms",Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,
                ScrollBars=ScrollBars.Vertical,MaxLength=0,Text=display};
            var label=new Label {Dock=DockStyle.Top,Height=65,Padding=new Padding(8),
                Text=prompts[Math.Max(0,Array.IndexOf(Messages.Codes,F.Language))]};
            var row=new FlowLayoutPanel {Dock=DockStyle.Bottom,Height=50,Padding=new Padding(6),AutoScroll=true};
            var no=new Button {Name="Decline",Text="Decline",AutoSize=true,DialogResult=DialogResult.Cancel};
            var yes=new Button {Name="Agree",Text="I agree · CRT only",AutoSize=true,DialogResult=DialogResult.OK};
            var more=new Button {Name="Notices",Text="View all notices",AutoSize=true};
            more.Click+=delegate{
                bool open=yes.Enabled;
                yes.Enabled=!open;
                view.Text=open ? text : display;
                more.Text=open ? "Back to terms" : "View all notices";
                view.Select(0,0);view.ScrollToCaret();
            };
            row.Controls.AddRange(new Control[]{no,more,yes});
            form.Controls.AddRange(new Control[]{view,label,row});
            form.CancelButton=no;
            form.Shown+=delegate {no.Focus();};
            if(form.ShowDialog()!=DialogResult.OK || !yes.Enabled)
                throw new OperationCanceledException();
        }
    }
}

// SPDX-License-Identifier: GPL-3.0-or-later
// Optional, separately supplied P0-8 engine. No game data is embedded here.
internal static partial class InstallPlay
{
    const long QrBytes=2540208128L;
    const string KitHash="5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98";
    const string PatchHash="38ef2510e6a5001f59770bfac67cef97a4deb2c67c47253d1223862d9549a97d";
    const string ElfHash="be4fe2d704e9503f66dcffafbac8a482fc3247ad1d565dac480c00a14b6e0c51";
    static string QMsg(params string[] rows){
        return rows[Math.Max(0,Array.IndexOf(Messages.Codes,F.Language))];
    }
    static string QFailure(string reason){
        return QMsg("QR setup stopped. Check the matching files and free space. Do not use unfinished files.",
            "QR 준비가 중단됐습니다. 파일 판본과 여유 공간을 확인하세요. 미완성 파일은 사용하지 마세요.",
            "QR 作成を中止しました。版と空き容量を確認し、未完成ファイルは使用しないでください。",
            "QR 准备已停止。请检查文件版本和可用空间。请勿使用未完成的文件。",
            "QR 準備已停止。請檢查檔案版本及可用空間。請勿使用未完成的檔案。")+"\n"+reason;
    }
    static FileStream QLock(string path,string pin){
        if(!LocalEdition.Local(path))throw new InvalidDataException("local");
        var f=File.OpenRead(path);
        try{
            if(F.Hash(f)!=pin)throw new InvalidDataException("hash");
            f.Position=0;
            return f;
        }catch{f.Dispose();throw;}
    }
    static void QSpace(long available){
        if(available<checked(required+QrBytes+16777216L))throw new IOException("space");
    }
    static void QEngine(string src,string kit,string original,string part){
        string engine=Path.Combine(kit,"engine");
        var locks=new System.Collections.Generic.List<FileStream>();
        try{
            stage="QR-KIT";
            var list=QLock(Path.Combine(kit,"SHA256SUMS.txt"),KitHash);
            locks.Add(list);
            string[] lines;
            using(var reader=new StreamReader(list,Encoding.UTF8,true,4096,true))
                lines=reader.ReadToEnd().Replace("\r","").Split('\n');
            string[] inputs={"apply.cjs","atlas.cjs","composite.cjs","encode.cjs","io.cjs",
                "mit-ops.cjs","origin.cjs","recipe.cjs","recipe.json","selective.json","vs-hooks.cjs"};
            foreach(var name in inputs){
                string line=Array.Find(lines,x=>x.Length==66+7+name.Length &&
                    x.Substring(64)=="  engine/"+name);
                if(line==null)throw new InvalidDataException("manifest");
                locks.Add(QLock(Path.Combine(engine,name),line.Substring(0,64).ToLowerInvariant()));
            }
            string node=Path.Combine(src,"Engine","node.exe");
            locks.Add(QLock(node,"14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5"));
            stage="QR-APPLY";
            var info=new System.Diagnostics.ProcessStartInfo(node,
                "--no-global-search-paths --no-addons apply.cjs --apply \""+original+"\" \""+part+"\"");
            info.UseShellExecute=false;info.CreateNoWindow=true;info.WorkingDirectory=engine;
            info.RedirectStandardOutput=true;info.RedirectStandardError=true;
            info.EnvironmentVariables.Clear();
            QrEnvironment.NodeEnvironment(info);
            using(var p=System.Diagnostics.Process.Start(info)){
                var stdout=p.StandardOutput.ReadToEndAsync();
                var stderr=p.StandardError.ReadToEndAsync();
                if(!p.WaitForExit(900000)){
                    stage="QR-TIMEOUT";
                    // Keep all input locks until this exact child has stopped writing.
                    try{
                        if(!p.HasExited)p.Kill();
                    }catch(InvalidOperationException){
                        if(!p.HasExited)throw;
                    }finally{
                        p.WaitForExit();
                    }
                    System.Threading.Tasks.Task.WaitAll(stdout,stderr);
                    throw new TimeoutException();
                }
                if(p.ExitCode!=0 || stderr.Result.Trim().Length!=0)throw new InvalidDataException("engine");
                stage="QR-RECEIPT";
                var report=new JavaScriptSerializer{MaxJsonLength=4096}.Deserialize<System.Collections.Generic.Dictionary<string,object>>(stdout.Result);
                if(!Object.Equals(report["mode"],"--apply") || !Object.Equals(report["outputReread"],true) ||
                   !Object.Equals(report["gameExecuted"],false) || !Object.Equals(report["outputHash"],IsoDigest) ||
                   !Object.Equals(report["elf"],ElfHash) || !Object.Equals(report["patch"],PatchHash) ||
                   !Object.Equals(report["operations"],962) || !Object.Equals(report["changedBytes"],364934) ||
                   Convert.ToInt64(report["bytesCompared"])!=QrBytes)throw new InvalidDataException("report");
            }
        }finally{foreach(var file in locks)file.Dispose();}
    }

    static string QPrepare(string src,string dest,string original,string bios,string kit){
        string parent=Path.GetDirectoryName(dest);
        Local(parent);Safe(parent);
        string output=Path.Combine(parent,"KXI-QR");
        string image=Path.Combine(output,LocalEdition.Name);
        stage="QR-COLLISION";
        if(File.Exists(output)||Directory.Exists(output)||String.Equals(dest,output,StringComparison.OrdinalIgnoreCase))
            throw new IOException("occupied");
        stage="QR-SPACE";
        QSpace(new DriveInfo(Path.GetPathRoot(parent)).AvailableFreeSpace);
        stage="QR-ORIGINAL";
        using(var source=QLock(original,Japanese))
        using(var firmware=QLock(bios,BiosDigest)){
            if(source.Length!=QrBytes)throw new InvalidDataException("size");
            var work=Path.Combine(parent,".kxi-qr-"+Guid.NewGuid().ToString("N"));
            if(Directory.Exists(work)||File.Exists(work))throw new IOException("busy");
            Directory.CreateDirectory(work);Safe(work);
            var part=Path.Combine(work,"pending.iso");
            QEngine(src,kit,original,part);
            stage="QR-OUTPUT";
            if(!LocalEdition.Valid(part))throw new InvalidDataException("invalid");
            // Neither move replaces a file. An incomplete write never gets the discovery name.
            stage="QR-COLLISION";
            File.Move(part,Path.Combine(work,LocalEdition.Name));
            Directory.Move(work,output);
            return image;
        }
    }

    static void QAsk(string text){
        using(var box=new Form{Name="SetupQr",Text="KOF XI Online · QR",StartPosition=FormStartPosition.CenterScreen,
            ClientSize=new System.Drawing.Size(540,205),AutoScaleMode=AutoScaleMode.Dpi}){
            var row=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=45};
            var cancel=new Button{Name="AbortQr",Text="Cancel",DialogResult=DialogResult.Cancel,AutoSize=true};
            var ok=new Button{Name="ContinueQr",Text="Continue",DialogResult=DialogResult.OK,AutoSize=true};
            row.Controls.AddRange(new Control[]{cancel,ok});
            box.Controls.AddRange(new Control[]{new TextBox{Name="Prompt",Multiline=true,ReadOnly=true,
                ScrollBars=ScrollBars.Vertical,Dock=DockStyle.Fill,Text=text},row});
            box.CancelButton=cancel;
            box.Shown+=delegate{cancel.Focus();};
            if(box.ShowDialog()!=DialogResult.OK)throw new OperationCanceledException();
        }
    }
    static string QConnect(string src,string dest,string original,string bios){
        string kit=Path.Combine(Path.GetDirectoryName(src),"QR-P086");
        string path=Path.Combine(Path.GetDirectoryName(dest),"KXI-QR",LocalEdition.Name);
        if(LocalEdition.Valid(path))return path;
        if(!Directory.Exists(kit)){
            QAsk(QMsg("Separate QR-P086 kit not found. Continue with offline setup only?",
               "독립 QR-P086 도구가 없습니다. 오프라인 설정만 계속할까요?",
               "QR-P086 がありません。オフライン設定のみ続行しますか？",
               "未找到 QR-P086。仅继续离线设置吗？","找不到 QR-P086。只繼續離線設定嗎？"));
            return null;
        }
        stage="QR-CONFIRM";
        QAsk(QMsg("Create and verify a separate QR image? Keep Setup open until it finishes.",
            "원본을 보존하고 별도 QR 이미지를 만들고 검증할까요? 완료될 때까지 설치기를 닫지 마세요.",
            "別の QR イメージを作成して検証しますか？完了まで閉じないでください。",
            "创建并验证独立 QR 镜像吗？请等待完成。","建立並驗證獨立 QR 映像嗎？請等待完成。")+
            "\r\n"+path);
        using(var wait=new Form{Text="KOF XI Online · QR",ControlBox=false,StartPosition=FormStartPosition.CenterScreen,
            ClientSize=new System.Drawing.Size(420,88),AutoScaleMode=AutoScaleMode.Dpi}){
            wait.Controls.AddRange(new Control[]{new Label{Dock=DockStyle.Fill,Text=QMsg(
                "Preparing and verifying the QR copy…","QR 사본을 준비하고 검증 중입니다…","QR コピーを作成・検証中…",
                "正在创建并验证 QR 副本…","正在建立並驗證 QR 副本…")},
                new ProgressBar{Dock=DockStyle.Bottom,Style=ProgressBarStyle.Marquee}});
            string ready=null;Exception failure=null;bool done=false;
            wait.FormClosing+=delegate(object o,FormClosingEventArgs e){if(!done)e.Cancel=true;};
            wait.Shown+=async delegate{
                try{ready=await System.Threading.Tasks.Task.Run(()=>QPrepare(src,dest,original,bios,kit));}
                catch(Exception ex){failure=ex;}
                finally{done=true;wait.Close();}
            };
            wait.ShowDialog();
            if(failure!=null)throw failure;
            if(!done||ready==null)throw new OperationCanceledException();
            return ready;
        }
    }
}
