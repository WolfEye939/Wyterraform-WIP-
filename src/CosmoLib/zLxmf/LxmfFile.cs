using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CosmoLib.zLxmf
{
    public static class LxmfFile
    {
        public static readonly byte[] FOUR_ZEROS = { 0x00, 0x00, 0x00, 0x00 };


        static SynchronizationContext _ctx = null;
        static SynchronizationContext SyncContext
        {
            get
            {
                if (_ctx == null)
                    _ctx = EnsureCtx(null);
                return _ctx;
            }
        }
        internal static void SyncSend(SendOrPostCallback d, object? state = null)
            => SyncContext.Send(d, state);
        internal static void SyncPost(SendOrPostCallback d, object? state = null)
            => SyncContext.Post(d, state);

        static SynchronizationContext EnsureCtx(SynchronizationContext context)
        {
            SynchronizationContext ctx = context;
            if (context == null)
                ctx = SynchronizationContext.Current;
            if (ctx == null)
                ctx = new SynchronizationContext();
            return ctx;
        }

        public static ILxmfFile FromFolder(string path, ILxmfFile lxmfImpl, SynchronizationContext context = null)
        {
            lxmfImpl.LoadFromContentDump(path);
            return lxmfImpl;
        }
        public static ILxmfFile FromFolder<TLxmfImpl>(string path, SynchronizationContext context = null)
            where TLxmfImpl : ILxmfFile
            => FromFolder(path, Create<TLxmfImpl>(context), context);
        


        public static ILxmfFile Create<TLxmfImpl>(SynchronizationContext context = null)
            where TLxmfImpl : ILxmfFile
            => LXMF_FROM_TYPE[typeof(TLxmfImpl)]();
        
        /*public static ILxmfFile FromFolder(string path, SynchronizationContext context = null)
            => FromFolder<LxmfFile_02_00_00>(path, new(), context);*/
        
        
        static readonly Dictionary<byte[], Func<ILxmfFile>> LXMF_FROM_FILE = new()
        {
            {
                new byte[] { 0x02, 0x00, 0x00 },
                () => new LxmfFile_02_00_00()
            },
            {
                new byte[] { 0x01, 0x01, 0x01 },
                () => new LxmfFile_01_01_01()
            },
        };
        
        static readonly Dictionary<Type, Func<ILxmfFile>> LXMF_FROM_TYPE = new()
        {
            {
                typeof(LxmfFile_02_00_00),
                () => new LxmfFile_02_00_00()
            },
            {
                typeof(LxmfFile_01_01_01),
                () => new LxmfFile_01_01_01()
            },
        };

        public static ILxmfFile FromFilePair(string hdPath, string bdPath, SynchronizationContext context = null)
        {
            var lxmfFile = new LxmfFile_HDBD();
            lxmfFile.LoadFromPairBytes(File.ReadAllBytes(hdPath), File.ReadAllBytes(bdPath));
            return lxmfFile;
        }


        public static ILxmfFile FromFile(string path, SynchronizationContext context = null)
        {
            byte[] bytes = File.ReadAllBytes(path);
            return FromBytes(bytes, context);
        }
        public static ILxmfFile FromBytes(byte[] bytes, SynchronizationContext context = null)
        {
            if (bytes.Length < 0x64)
                throw new Exception("wtf that's too small lmao");
            
            ILxmfFile ret = null;
            foreach (var variant in LXMF_FROM_FILE)
            {
                byte[] key = variant.Key;
                int keyLength = key.Length;
                int matchedLength = 0;
                for (int i = 0; i < keyLength; i++)
                {
                    byte keyByte = key[i];
                    byte fileByte = bytes[i + 4];
                    string output = $"keyByte: {keyByte}\nfileByte: {fileByte}";
                    bool bytesMatch = keyByte == fileByte;
                    output += "\n" + (bytesMatch ? "MATCHED" : "DIFFERENT");
                    if (bytesMatch)
                        matchedLength++;
                    output += $"\nmatchedLength after: {matchedLength}";
                    Console.WriteLine(output);
                }

                if (matchedLength >= keyLength)
                {
                    Console.WriteLine("LENGTH MATCHED");
                    ret = variant.Value();
                    break;
                }
            }

            if (ret != null)
            {
                ret.LoadFromBytes(bytes);
                return ret;
            }
            else
            {
                Console.WriteLine("RETURNING NULL?? ");
                return null;
            }
        }

        /*public void Unpack(string contentPath)
        {
            if (!Directory.Exists(contentPath))
                Directory.CreateDirectory(contentPath);
            
            /*await Task.Run(() =>
            {* /
            foreach (var subFile in SubFiles)
            {
                string outName = Path.Combine(contentPath, subFile.ContentOutputName);
                Console.WriteLine(outName);
                string dirName = Path.GetDirectoryName(outName);
                if (!Directory.Exists(dirName))
                    Directory.CreateDirectory(dirName);
                    
                File.WriteAllBytes(outName, subFile.Data);
            }
        }*/

        /*public void Pack(string outPath)
        {
            byte subFileCount = (byte)(SubFiles.Count);
            byte[] headerBytes = new byte[]
            {
                0x46, 0x4D, 0x58, 0x4C, 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, subFileCount, 0x00, 0x00, 0x00, 0x20, 
                0x00, 0x00, 0x04, 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,         0x00, 0x00, 0x00, 0x00, 0x00, 
                0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,         0x00, 0x00, 0x00, 0x00, 0x00, 
                0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,         0x00, 0x00, 0x00, 0x00, 0x00, 
                //, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00
                //, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x45, 0x80, 0x00, 0x00, 0x00, 0x00
                //, 0x00, 0x00, 0x09, 0xA0
            };

            
            List<byte> subFileOffsetTableL = new List<byte>();
            List<byte> subFileDataL = new List<byte>();
            List<byte> subFileEntryNamesL = new List<byte>();
            
            List<int> subFileDataPrecedingLengths = new List<int>()
            {
                0
            };
            foreach (LxmfSubFile file in SubFiles)
            {
                subFileDataL.AddRange(file.Data);
                subFileDataPrecedingLengths.Add(subFileDataPrecedingLengths.Last() + file.DataLength);
            }
            subFileDataPrecedingLengths.RemoveAt(0);
            int offsetToData = headerBytes.Length + (subFileCount * LxmfSubFile.SUBFILE_HEADMARKER_LENGTH);
            int offsetToFooter = offsetToData + subFileDataL.Count;

            int dataWrittenThusFar = 0;

            for (int fileIndex = 0; fileIndex < SubFiles.Count; fileIndex++)
            {
                LxmfSubFile file = SubFiles[fileIndex];
                /*subFileDataOffsetsL.Add(file.DataLength + 
                    (
                        (subFileDataOffsetsL.Count > 0)
                            ? subFileDataOffsetsL.Last()
                            : 0
                    ));* /
                

                subFileOffsetTableL.AddRange(FOUR_ZEROS);

                byte[] length = EndianHelper.GetBytes(file.DataLength);
                subFileOffsetTableL.AddRange(length);
                
                subFileOffsetTableL.AddRange(FOUR_ZEROS);

                int dataStart = offsetToData + dataWrittenThusFar; //headerBytes.Length + subFileDataPrecedingLengths[fileIndex];
                subFileOffsetTableL.AddRange(EndianHelper.GetBytes(dataStart));
                dataWrittenThusFar += file.DataLength;
                
                subFileOffsetTableL.AddRange(FOUR_ZEROS);
                
                
                int entryNameOffset = offsetToFooter + subFileEntryNamesL.Count;
                subFileOffsetTableL.AddRange(EndianHelper.GetBytes(entryNameOffset));


                /*int end = dataStart + file.DataLength;
                subFileOffsetTableL.AddRange(EndianHelper.GetBytes(end));* /
                /*for (int i = 0; i < 0x4; i++)
                {
                    subFileOffsetTableL.Add(0x00);
                }* /
                for (int i = 0; i < 0x2; i++)
                {
                    subFileOffsetTableL.AddRange(length);
                }



                subFileEntryNamesL.AddRange(file.GetEntryNameBytes());
            }

            
            /*List<byte> entryTableL = new List<byte>();
            foreach (LxmfSubFile file in SubFiles)
            {
                //BitConverter.GetBytes()
            }
            byte[] subFileData = subFileDataL.ToArray();* /
            List<byte> outBytes = headerBytes.ToList();
            outBytes.AddRange(subFileOffsetTableL);
            outBytes.AddRange(subFileDataL);
            outBytes.AddRange(subFileEntryNamesL);

            File.WriteAllBytes(outPath, outBytes.ToArray());
        }*/
        

        public static void LoadFromFile(this ILxmfFile file, string path)
        {
            byte[] bytes = File.ReadAllBytes(path);
            file.LoadFromBytes(bytes);
        }

        public static void Unpack(this ILxmfFile file, string contentDir)
        {
            if (!Directory.Exists(contentDir))
                Directory.CreateDirectory(contentDir);
            
            /*await Task.Run(() =>
            {*/
            foreach (var subFile in file.SubFiles)
            {
                Debug.WriteLine($"EntryName: '{subFile.EntryName}'\nContentOutputName: '{subFile.ContentOutputName}'");

                string name = subFile.ContentOutputName;
                if (string.IsNullOrEmpty(name) || string.IsNullOrWhiteSpace(name))
                    name = subFile.EntryName;
                
                name = name.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);
                //name = Path.GetFileName(name);


                string subOutPath = Path.Combine(contentDir, name);
                Console.WriteLine(subOutPath);
                
                string dirPath = Path.GetDirectoryName(subOutPath);
                if (!Directory.Exists(dirPath))
                    Directory.CreateDirectory(dirPath);
                    
                File.WriteAllBytes(subOutPath, subFile.Data);
            }
            Debug.WriteLine("Unpack complete.");
        }

        
        public static void Pack(this ILxmfFile file, string outPath)
        {
            File.WriteAllBytes(outPath, file.ToBytes());
        }
    }
}