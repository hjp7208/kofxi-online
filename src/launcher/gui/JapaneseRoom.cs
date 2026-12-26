using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Security.Cryptography;
using System.Text;

namespace KofXiOnline
{
    // SLPS-25660 VER1.03 only. Never install this profile in the user's PCSX2 folder.
    internal sealed class JapaneseRoom
    {
        static readonly string[] Buttons={"Up","Down","Left","Right","Square","Cross","Triangle","Circle","Select","Start","R1","L1","R2","L2"};
        internal static string Ps2Button(int index) { return Buttons[index]; }
        internal static string Keyboard(int k)
        {
            if((k>=65 && k<=90)||(k>=48 && k<=57)) return ((char)k).ToString();
            if(k>=112 && k<=135) return "F"+(k-111);
            int[] codes={8,9,13,16,17,18,32,33,34,35,36,37,38,39,40,45,46,186,187,188,189,190,191,192,219,220,221,222};
            string[] names={"Backspace","Tab","Return","Shift","Control","Alt","Space","PageUp","PageDown","End","Home","Left","Up","Right","Down","Insert","Delete","Semicolon","Equal","Comma","Minus","Period","Slash","QuoteLeft","BracketLeft","Backslash","BracketRight","Apostrophe"};
            int i=Array.IndexOf(codes,k);
            if(i<0) throw new InvalidDataException("Unsupported PCSX2 key "+k+". Change KEY SETTINGS.");
            return names[i];
        }
    }
}