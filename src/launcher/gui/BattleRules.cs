using System;
using System.IO;
using System.Linq;

namespace KofXiOnline
{
    // Wire order is the Japanese game option block, not the dropdown order.
    internal static class BattleRules
    {
        static readonly string[] time={"Slow","Little Slow","Normal","Little Fast","Fast","Stop"};
        static readonly int[] maximum={1,7,5,1,2,7,7,1,1,1,1};
        internal static bool Valid(int[] bytes)
        {
            return bytes!=null && bytes.Length==maximum.Length &&
                bytes.Select((v,i)=>v>=0 && v<=maximum[i]).All(ok=>ok);
        }

        internal static int[] Encode(string[] fields)
        {
            if(fields==null || fields.Length!=11)throw new InvalidDataException("Battle settings");
            var data=new int[11];
            data[0]=fields[0]=="Arcade"?1:0;
            data[1]=int.Parse(fields[1])-1;
            data[2]=Array.IndexOf(time,fields[2]);
            data[3]=fields[4]=="On"?1:0;
            data[4]=int.Parse(fields[3])-1;
            for(int i=5;i<=6;i++)data[i]=int.Parse(fields[i])-1;
            for(int i=7;i<=10;i++)data[i]=fields[i]=="Max"?1:0;
            if(!Valid(data) || !Decode(data).SequenceEqual(fields))throw new InvalidDataException("Battle settings");
            return data;
        }

        internal static string[] Decode(int[] data)
        {
            if(!Valid(data))throw new InvalidDataException("Battle settings");
            var fields=new string[11];
            fields[0]=data[0]==1?"Arcade":"Arrange";
            fields[1]=(data[1]+1).ToString();
            fields[2]=time[data[2]];
            fields[3]=(data[4]+1).ToString();
            fields[4]=data[3]==1?"On":"Off";
            for(int i=5;i<=6;i++)fields[i]=(data[i]+1).ToString();
            for(int i=7;i<=10;i++)fields[i]=data[i]==1?"Max":"Normal";
            return fields;
        }
    }
}
