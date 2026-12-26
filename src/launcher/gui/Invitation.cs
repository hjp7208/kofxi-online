using System;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace KofXiOnline
{
    // GUI only. IPv4, big-endian port, UUID in printed byte order, SHA-256[0..4).
    // The checksum detects transcription errors. The original UUID authenticates the peer.
    internal static class Invitation
    {
        const string Prefix="KOFXI-";
        const int Payload=22;

        static string Format(byte[] bytes)
        {
            return Prefix+Convert.ToBase64String(bytes).TrimEnd('=').Replace('+','-').Replace('/','_');
        }

        static byte[] Digest(byte[] bytes)
        {
            using(var sha=SHA256.Create()) return sha.ComputeHash(bytes,0,Payload);
        }

        // The caller validates the editable endpoint before encoding.
        internal static string Encode(string endpoint,Guid room)
        {
            var parts=endpoint.Split(':');
            var bytes=new byte[Payload+4];
            IPAddress.Parse(parts[0]).GetAddressBytes().CopyTo(bytes,0);
            int port=UInt16.Parse(parts[1],CultureInfo.InvariantCulture);
            bytes[4]=(byte)(port>>8);
            bytes[5]=(byte)(port&255);
            string hex=room.ToString("N");
            for(int i=0;i<16;i++) bytes[6+i]=Convert.ToByte(hex.Substring(i*2,2),16);
            Array.Copy(Digest(bytes),0,bytes,Payload,4);
            return Format(bytes);
        }

        internal static bool TryDecode(string text,out string endpoint,out string room)
        {
            endpoint=room=null;
            if(text==null || text.Length!=41 || !text.StartsWith(Prefix,StringComparison.Ordinal))return false;
            var body=text.Substring(Prefix.Length);
            if(!Regex.IsMatch(body,@"\A[A-Za-z0-9_-]{35}\z"))return false;
            var bytes=Convert.FromBase64String(body.Replace('-','+').Replace('_','/')+"=");
            if(Format(bytes)!=text)return false; // Reject nonzero unused bits.
            var digest=Digest(bytes);
            for(int i=0;i<4;i++)if(bytes[Payload+i]!=digest[i])return false;
            int port=(bytes[4]<<8)|bytes[5];
            var ip=new IPAddress(new[]{bytes[0],bytes[1],bytes[2],bytes[3]});
            var id=Guid.ParseExact(BitConverter.ToString(bytes,6,16).Replace("-",""),"N");
            if(port==0 || ip.Equals(IPAddress.Any) || id==Guid.Empty)return false;
            endpoint=ip.ToString()+":"+port.ToString(CultureInfo.InvariantCulture);
            room=id.ToString("D");
            return true;
        }
    }
}
