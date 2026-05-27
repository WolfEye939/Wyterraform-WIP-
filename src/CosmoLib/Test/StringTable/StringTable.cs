using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CosmoLib
{
    public static class StringTable
    {
        public static void Test
        (
            string inPathBase,
            string outDir,
            string inPathSuffix = ".bin"
        )
        {
            string tablePath = $"{inPathBase}{inPathSuffix}";
            string indexPath = $"{inPathBase}Index{inPathSuffix}";
            
            var tableBytes = File.ReadAllBytes(tablePath);
            var indexBytes = File.ReadAllBytes(indexPath);

            List<string> stringsInTable = new List<string>();
            uint tableByteCount = (uint)(tableBytes.LongLength);
            for (uint i = 0; i < tableByteCount; i++)
            {
                byte currentByte = tableBytes[i];
                if (currentByte == 0x00)
                    continue;
                
                string str = EndianHelper.StringFromBytes(tableBytes, i);
                var strLength = str.Length;
                if (strLength > 0)
                {
                    str = str.Replace('\r', '\n');
                    while (str.Contains("\n\n"))
                    {
                        str = str.Replace("\n\n", "\n");
                    }
                    str = str.Replace('\n', ' ');

                    stringsInTable.Add(str);
                    i += (uint)strLength;
                }
            }
            File.WriteAllLines(Path.Combine(outDir, "strings.txt"), stringsInTable);
        }
    }
}