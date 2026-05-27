using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CosmoLib;

namespace Wyterraform.Scriptable
{
    internal static class HitCLI
    {
        public static void Test_HitToObj(string inPath, string outPath)
        {
            var file = new HitFile();
            file.ReadFile(inPath);
            file.DumpToFolder(outPath);
        }
    }
}