using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CosmoLib
{
    public partial class HitFile
    {
        internal const uint VERTEX_FLOAT_COUNT = 4;
        internal const uint HEAD_SUBMESHES_START_OFFSET = 0x50;
        internal const uint HEAD_SUBMESH_PART_LENGTH = 0x30;
        internal const uint FACE_LENGTH = 0x90;

        ObservableCollection<HitSubmesh> _submeshes = new();
        public ObservableCollection<HitSubmesh> Submeshes
        {
            get => _submeshes;
        }

        public void ReadFile(string inPath)
            => Read(File.ReadAllBytes(inPath));
        public void Read(byte[] bytes)
        {
            var submeshCount = Math.Max(EndianHelper.FromBytes<UInt32>(bytes, 0x04), EndianHelper.FromBytes<UInt32>(bytes, 0x28));
            submeshCount = Math.Max(submeshCount, 3);
            
            uint submeshesHeadStart = EndianHelper.FromBytes<UInt32>(bytes, 0x14);
            
            var byteCount = (uint)(bytes.Length);
            uint headByteIndex = submeshesHeadStart;

            uint smIndex = 0;
            while (true)
            {
                if (Submeshes.Count > 0)
                {
                    if (EndianHelper.FromBytes<UInt32>(bytes, headByteIndex + 0x2C) == 0)
                        break;
                }
                
                
                var submesh = HitSubmesh.GetSubmesh(ref bytes, ref headByteIndex);
                if (submesh != null)
                    Submeshes.Add(submesh);
                smIndex++;
            }
        }

        public void DumpToFolder(string outPath)
        {
            List<string> writtenPaths = new();
            foreach (var submesh in Submeshes)
            {
                string chunkOutPathNoExt = Path.Combine(outPath, submesh.Name);
                string chunkOutPath = chunkOutPathNoExt + ".obj";
                if (writtenPaths.Contains(chunkOutPath))
                {
                    int maxCount = 7;
                    int duplicateIndex = 2;
                    while (writtenPaths.Contains(chunkOutPath))
                    {
                        chunkOutPath = chunkOutPathNoExt + $"-({duplicateIndex})" + ".obj";
                        duplicateIndex++;
                        if (duplicateIndex > maxCount)
                        {
                            Debug.WriteLine("MAX COUNT REACHED");
                            chunkOutPath = chunkOutPathNoExt + $"--m-({duplicateIndex}-{writtenPaths.Count})" + ".obj";
                            break;
                        }
                    }
                }
                
                if (File.Exists(chunkOutPath))
                    File.Delete(chunkOutPath);
                
                submesh.DumpToObjFile(chunkOutPath);
                writtenPaths.Add(chunkOutPath);

                Console.WriteLine($"File '{chunkOutPath}' written");
            }
        }
    }
}