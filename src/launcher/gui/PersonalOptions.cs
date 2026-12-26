using System;
using System.Globalization;

namespace KofXiOnline
{
    internal static class PersonalOptions
    {
        // Native order. Preserve signed screen offsets until the byte write.
        internal static int[] Encode(string[] sound,string[] graphic)
        {
            return new[]{
                sound[0]=="Stereo" ? 0 : 1, sound[1]=="Arcade" ? 1 : 0,
                int.Parse(sound[2]),int.Parse(sound[3]),
                graphic[0]=="Type A" ? 0 : 1,int.Parse(graphic[4].Substring(5))-1,
                graphic[3]=="Normal" ? 0 : 1,
                int.Parse(graphic[1],CultureInfo.InvariantCulture),
                int.Parse(graphic[2],CultureInfo.InvariantCulture),
                graphic[5]=="On" ? 1 : 0,graphic[6]=="Simple" ? 1 : 0
            };
        }
    }
}
