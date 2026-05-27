using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using CosmoLib.Lxmf;

namespace Wyterraform.Scriptable
{
    internal static class LxmfCLI2
    {
        const string _H_01_01_01 = "01_01_01";
        const string _H_02_00_00 = "02_00_00";


        public const string CONTENT_LIST_NAME = "contents.txt";
        public static void UnpackLxmf(string inPath, string contentPath)
        {
            Debug.WriteLine("NEW LXMF");
            if (!LxmfFile.TryOpenFile(inPath, out LxmfFile lxmf))
                throw new();

            List<string> contentFileNames = new();
            foreach (var subFile in lxmf.SubFiles)
            {
                string outPath = Path.Combine(contentPath, subFile.FileName.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                string outDir = Path.GetFullPath(Path.Combine(outPath, ".."));
                if (!Directory.Exists(outDir))
                    Directory.CreateDirectory(outDir);
                Debug.WriteLine($"SUBFILE INFO:\n\t{nameof(outPath)}: '{outPath}'\n\t{nameof(outDir)}: '{outDir}'");
                File.WriteAllBytes(outPath, subFile.Data);
                contentFileNames.Add(subFile.FileName);
            }
            
            string contentListPath = Path.Combine(contentPath, CONTENT_LIST_NAME);
            File.WriteAllLines(contentListPath, contentFileNames);
        }
        
        public static void PackLxmf(string inPath, string outPath, LxmfMode lxmfMode = LxmfMode.H_02_00_00)
        {
            Debug.WriteLine("NEW LXMF");
            var lxmf = LxmfFile.Create<Lxmf_2_0_0_0>();
            
            List<string> filePaths = new();
            
            string contentDirPath = inPath;
            if (File.Exists(inPath))
            {
                Debug.WriteLine("FROM FILE LIST");
                contentDirPath = Path.GetFullPath(Path.Combine(inPath, ".."));
                
                filePaths = File
                    .ReadAllLines(inPath)
                    .Where(x => !(string.IsNullOrEmpty(x) || string.IsNullOrWhiteSpace(x)))
                    .ToList()
                ;
                
                int pathCount = filePaths.Count;
                for (int i = 0; i < pathCount; i++)
                {
                    string currentPath = filePaths[i];
                    if (!Path.IsPathRooted(currentPath))
                        filePaths[i] = Path.Combine(contentDirPath, currentPath);
                }
            }
            else
            {
                AddFromDir(contentDirPath, ref filePaths);
            }

            foreach (string rawPath in filePaths)
            {
                string path = rawPath.Substring(contentDirPath.Length).Replace(Path.DirectorySeparatorChar, '/').TrimStart('/');
                Debug.WriteLine(path);
                var data = File.ReadAllBytes(rawPath);
                
                lxmf.AddSubFile(path, data);
            }
            lxmf.TryWriteFile(outPath);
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
    }
}