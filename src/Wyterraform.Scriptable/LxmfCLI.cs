using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using CosmoLib.zLxmf;

namespace Wyterraform.Scriptable
{
    internal enum LxmfMode
    {
        H_01_01_01 = 1,
        H_02_00_00,
        H_HDBD
    }

    internal static class LxmfCLI
    {
        const string _H_01_01_01 = "01_01_01";
        const string _H_01_01_01__MOT = "MOT";
        const string _H_02_00_00 = "02_00_00";
        const string _H_HDBD = "HD_BD";
        
        
        static bool _mot = false;
        public static bool TryParseLxmfMode(string str, out LxmfMode mode)
        {
            _mot = false;
            if (int.TryParse(str, out int modeNum) && (modeNum == 1))
            {
                mode = LxmfMode.H_01_01_01;
                return true;
            }
            else
            {
                string str2 = str.Replace(',', '_');
                
                /*if (Enum.TryParse<LxmfMode>(str2, out mode))
                    return true;
                else if (Enum.TryParse<LxmfMode>($"H_{str2}", out mode))
                    return true;*/
                
                
                if
                (
                    (str == _H_01_01_01)
                    ||
                    (str2 == _H_01_01_01)
                )
                {
                    mode = LxmfMode.H_01_01_01;
                }
                else if
                (
                    (str == _H_02_00_00)
                    ||
                    (str2 == _H_02_00_00)
                )
                {
                    mode = LxmfMode.H_02_00_00;
                }
                else if
                (
                    (str == _H_01_01_01__MOT)
                    ||
                    (str2 == _H_01_01_01__MOT)
                )
                {
                    mode = LxmfMode.H_01_01_01;
                    _mot = true;
                }
                else if
                (
                    (str == _H_HDBD)
                    ||
                    (str2 == _H_HDBD)
                )
                {
                    mode = LxmfMode.H_HDBD;
                }
                else
                    goto noMatch;
                
                return true;
            }

            noMatch:
            mode = (LxmfMode)(-1);
            return false;
        }

        static readonly IReadOnlyDictionary<LxmfMode, Type> _LXMF_TYPE_MAP = new Dictionary<LxmfMode, Type>()
        {
            { LxmfMode.H_01_01_01, typeof(LxmfFile_01_01_01) },
            { LxmfMode.H_02_00_00, typeof(LxmfFile_02_00_00) },
            { LxmfMode.H_HDBD, typeof(LxmfFile_HDBD) },
        };


        public static void PackLxmf(string inPath, string outPath, LxmfMode lxmfMode)
        {
            bool inFile = File.Exists(inPath);
            //contentPath = inPath;
            //var refFile = LxmfFile.FromFile(inPath.Replace(".content", string.Empty));
            ILxmfFile file = null;
            if (lxmfMode == LxmfMode.H_01_01_01)
            {
                file = inFile
                    ? LxmfFile.Create<LxmfFile_01_01_01>()
                    : LxmfFile.FromFolder<LxmfFile_01_01_01>(inPath)
                ;
                
                
                if (_mot)
                {
                    var motEntry = file.SubFiles.FirstOrDefault(x => x.EntryName == "MOT");
                    if (motEntry != null)
                    {
                        file.SubFiles.Remove(motEntry);
                        file.SubFiles.Add(motEntry);
                    }
                    _mot = false;
                }
            }
            else if (lxmfMode == LxmfMode.H_02_00_00)
            {
                file = inFile
                    ? LxmfFile.Create<LxmfFile_02_00_00>()
                    : LxmfFile.FromFolder<LxmfFile_02_00_00>(inPath)
                ;
            }
            else
                throw new();
            
            if (inFile)
            {
                string inDir = Path.GetFullPath(Path.Combine(inPath, ".."));
                Debug.WriteLine($"inPath: '{inPath}'\ninDir: '{inDir}'");
                string[] lines = File.ReadAllLines(inPath);
                //var lineCount = Math.Round(lines.Length / 2.0, 0, MidpointRounding.ToZero);
                var lineCount = lines.Length / 2;

                for (int i = 0; i < lineCount; i++)
                {
                    int index = i * 2;
                    string entryName = lines[index];
                    string srcPathRaw = lines[index + 1];
                    
                    
                    if (string.IsNullOrEmpty(srcPathRaw) || string.IsNullOrWhiteSpace(srcPathRaw))
                        srcPathRaw = entryName;
                    else
                        srcPathRaw = srcPathRaw.Replace('/', Path.DirectorySeparatorChar);
                    
                    string srcPath = Path.Combine(inDir, srcPathRaw);
                    
                    Debug.WriteLine($"\nentryName: '{entryName}'\nsrcPathRaw: '{srcPathRaw}'\nsrcPath: '{srcPath}'\n");
                    
                    
                    var subFileBytes = File.ReadAllBytes(srcPath);
                    
                    var subFile = new LxmfSubFile(subFileBytes, entryName);
                    file.SubFiles.Add(subFile);
                }
            }
            else
            {
                foreach (var subFile in file.SubFiles.ToList())
                {
                    string entryName = subFile.EntryName;
                    if
                    (
                        (true == false)
                        || entryName.Contains("z_z", StringComparison.OrdinalIgnoreCase)
                        || entryName.Contains("-orig", StringComparison.OrdinalIgnoreCase)
                        || entryName.Contains(".content", StringComparison.OrdinalIgnoreCase)
                    )
                    {
                        file.SubFiles.Remove(subFile);
                    }
                }
            }
            //file.SubFiles = new ObservableCollection<LxmfSubFile>(file.SubFiles.OrderBy(x => refFile.SubFiles.IndexOf(refFile.SubFiles.First(y => x.EntryName == y.EntryName))));
            file.Pack(outPath);
        }

        static void AddFromDir(string dirToEnumerate, ref List<string> filePaths)
        {
            foreach (string entryPath in Directory.EnumerateFileSystemEntries(dirToEnumerate))
            {
                if (Directory.Exists(entryPath))
                    AddFromDir(entryPath, ref filePaths);
                else
                    filePaths.Add(entryPath);
            }
        }


        
        public static void UnpackLxHdBd(string hdPath, string bdPath, string contentPath = null)
        {
            var file = LxmfFile.FromFilePair(hdPath, bdPath);
            file.Unpack(contentPath);
            long totalLength = 0;
            foreach (var subFile in file.SubFiles)
            {
                totalLength += subFile.DataLength;
            }
            Console.WriteLine($"totalLength: {totalLength}");
            /*while (true)
            {
                Console.WriteLine("Press any key to rebuild file, or Escape to exit");
                if (Console.ReadKey().Key == ConsoleKey.Escape)
                    break;
            }*/
        }

        public static void UnpackLxmf(string inPath, string contentPath)
        {
            /*contentPath = outPath;
            if (outPath == null)
                contentPath = inPath + ".content";*/
            

            var file = LxmfFile.FromFile(inPath);
            file.Unpack(contentPath);

            List<string> fileEntries = new List<string>();
            long totalLength = 0;
            foreach (var subFile in file.SubFiles)
            {
                fileEntries.Add(subFile.ContentOutputName);
                fileEntries.Add((subFile.EntryName != subFile.ContentOutputName) ? subFile.ContentOutputName : string.Empty);

                totalLength += subFile.DataLength;
            }
            File.WriteAllLines(Path.Combine(contentPath, "contents.txt"), fileEntries.ToArray());
            Console.WriteLine($"totalLength: {totalLength}");
            /*while (true)
            {
                Console.WriteLine("Press any key to rebuild file, or Escape to exit");
                if (Console.ReadKey().Key == ConsoleKey.Escape)
                    break;
            }*/
        }


        static void ValidateDB_LXMF(string dumpDir, string diskDB_RefDir, string logPath)
        {
            int numCorrect = 0;
            int numNoMatch = 0;
            List<string> noMatchNames = new List<string>();
            IEnumerable<string> dumpedFilePaths = Directory.EnumerateFiles(dumpDir);
            int dumpedFilePathsCount = dumpedFilePaths.Count();
            foreach (string p in dumpedFilePaths)
            {
                string subFileName = Path.GetFileName(p);

                string looseBinPath = Path.Combine(diskDB_RefDir, subFileName);
                if (!File.Exists(looseBinPath))
                {
                    numNoMatch++;
                    noMatchNames.Add(subFileName);
                    continue;
                }

                byte[] dumpedBytes = File.ReadAllBytes(p);
                byte[] looseBinBytes = File.ReadAllBytes(looseBinPath);
                int dumpedBytesLength = dumpedBytes.Length;
                bool isCorrect = dumpedBytesLength == looseBinBytes.Length;
                if (isCorrect)
                {
                    uint correctBytes = 0;
                    for (int i = 0; i < dumpedBytesLength; i++)
                    {
                        if (dumpedBytes[i] != looseBinBytes[i])
                        {
                            correctBytes = 0;
                            break;
                        }
                        
                        correctBytes++;
                    }
                    Console.WriteLine($"{correctBytes}, {dumpedBytesLength}");
                    isCorrect = correctBytes == dumpedBytesLength;
                }
                if (isCorrect)
                    numCorrect++;
                else
                    Console.WriteLine($"'{subFileName}' was incorrect");
            }
            Console.WriteLine($"{numCorrect}/{dumpedFilePathsCount} dumped correctly (a byte-for-byte match)");
            if (numNoMatch > 0)
                Console.WriteLine($"{numNoMatch}/{dumpedFilePathsCount} had no loose .bin file to match against");
            
            int numDumpedWrong = dumpedFilePathsCount - (numCorrect + numNoMatch);
            if (numDumpedWrong > 0)
                Console.WriteLine($"{numDumpedWrong}/{dumpedFilePathsCount} dumped incorrectly (a byte-for-byte match)");
            
            File.WriteAllLines
            (
                Directory.Exists(logPath)
                    ? Path.Combine(logPath, "files-trapped-in-db-baby-jail.txt")
                    : logPath
                , noMatchNames
            );
        }
    }
}