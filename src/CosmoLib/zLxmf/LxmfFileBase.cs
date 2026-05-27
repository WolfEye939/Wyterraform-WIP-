using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CosmoLib.zLxmf
{
    public abstract class LxmfFileBase : ILxmfFile
    {
        public ObservableCollection<ILxmfSubFile> SubFiles
        {
            get;
            protected set;
        }

        public virtual void LoadFromContentDump(string path)
        {   
            foreach (LxmfSubFile subFile in GetFromPath(path, null))
            {
                LxmfFile.SyncSend(_ => SubFiles.Add(subFile), null);
            }
        }

        public abstract void LoadFromBytes(byte[] bytes);
        public virtual void LoadFromPairBytes(byte[] hdBytes, byte[] bdBytes)
            => throw new NotImplementedException();

        protected abstract byte[] GetHeaderBytes();
        public virtual byte[] ToBytes()
        {
            int subFileCount = SubFiles.Count;
            byte[] headerBytes = GetHeaderBytes();

            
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
                subFileDataPrecedingLengths.Add(subFileDataPrecedingLengths.Last() + (int)(file.DataLength));
            }
            subFileDataPrecedingLengths.RemoveAt(0);
            int offsetToData = headerBytes.Length + (subFileCount * LxmfSubFile.SUBFILE_HEADMARKER_LENGTH);
            int offsetToFooter = offsetToData + subFileDataL.Count;

            int dataWrittenThusFar = 0;

            for (int fileIndex = 0; fileIndex < SubFiles.Count; fileIndex++)
            {
                ILxmfSubFile file = SubFiles[fileIndex];
                /*subFileDataOffsetsL.Add(file.DataLength + 
                    (
                        (subFileDataOffsetsL.Count > 0)
                            ? subFileDataOffsetsL.Last()
                            : 0
                    ));*/
                

                subFileOffsetTableL.AddRange(LxmfFile.FOUR_ZEROS);

                byte[] length = EndianHelper.ToBytes(file.DataLength);
                subFileOffsetTableL.AddRange(length);
                
                subFileOffsetTableL.AddRange(LxmfFile.FOUR_ZEROS);

                int dataStart = offsetToData + dataWrittenThusFar; //headerBytes.Length + subFileDataPrecedingLengths[fileIndex];
                subFileOffsetTableL.AddRange(EndianHelper.ToBytes(dataStart));
                dataWrittenThusFar += (int)(file.DataLength);
                
                subFileOffsetTableL.AddRange(LxmfFile.FOUR_ZEROS);
                
                
                int entryNameOffset = offsetToFooter + subFileEntryNamesL.Count;
                subFileOffsetTableL.AddRange(EndianHelper.ToBytes(entryNameOffset));


                /*int end = dataStart + file.DataLength;
                subFileOffsetTableL.AddRange(EndianHelper.GetBytes(end));*/
                /*for (int i = 0; i < 0x4; i++)
                {
                    subFileOffsetTableL.Add(0x00);
                }*/
                for (int i = 0; i < 0x2; i++)
                {
                    subFileOffsetTableL.AddRange(length);
                }



                subFileEntryNamesL.AddRange(GetFooterEntryForSubFile(file));
            }

            
            /*List<byte> entryTableL = new List<byte>();
            foreach (LxmfSubFile file in SubFiles)
            {
                //BitConverter.GetBytes()
            }
            byte[] subFileData = subFileDataL.ToArray();*/
            List<byte> outBytes = headerBytes.ToList();
            outBytes.AddRange(subFileOffsetTableL);
            outBytes.AddRange(subFileDataL);
            outBytes.AddRange(subFileEntryNamesL);

            return outBytes.ToArray();
        }

        protected virtual List<byte> GetFooterEntryForSubFile(ILxmfSubFile file)
            => (file is LxmfSubFile lfile)
                ? lfile.GetEntryNameBytes()
                : new()
            ;

        
        protected virtual IEnumerable<LxmfSubFile> GetFromPath(string path, string prev)
        {
            List<LxmfSubFile> subFiles = new List<LxmfSubFile>();
            foreach (string s in Directory.EnumerateFiles(path))
            {
                string prevName = Path.GetFileName(s);
                if (prev != null)
                {
                    prevName = Path.Combine(prev, prevName);
                }
                prevName = prevName.Replace(Path.DirectorySeparatorChar, '/');
                subFiles.Add(new LxmfSubFile(s, prevName));
            }
            foreach (string s in Directory.EnumerateDirectories(path))
            {
                string prevName = Path.GetFileName(s);
                if (prev != null)
                {
                    prevName = Path.Combine(prev, prevName);
                }
                prevName = prevName.Replace(Path.DirectorySeparatorChar, '/');
                subFiles.AddRange(GetFromPath(s, prevName));
            }
            return subFiles;
        }

        internal LxmfFileBase()
        {
            LxmfFile.SyncSend(_ => SubFiles = new ObservableCollection<ILxmfSubFile>());
        }
    }
}