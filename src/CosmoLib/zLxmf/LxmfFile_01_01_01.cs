using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CosmoLib.zLxmf
{
    public class LxmfFile_01_01_01 : LxmfFileBase
    {
        static readonly LxmfSubFileParseParams SubFileParseParams = new LxmfSubFileParseParams()
        {
            OffsetToDataStart = 0x04,
            OffsetsToDataLength = new UInt32[] { 0x0C, 0x1C },
            OffsetToEntryName = 0x14
        };
        
        
        
        

        
        public override void LoadFromBytes(byte[] bytes)
        {
            int length = bytes.Length;
            if (length < 0x64)
                throw new Exception("wtf that's too small lmao");

            
            var fileCount = EndianHelper.FromBytes<UInt32>(bytes, 0x08);
            //Console.WriteLine($"FILE COUNT: {fileCount}");
            int totalFilesSize = 0;
            for (int fileIndex = 0; fileIndex < fileCount; fileIndex++)
            {
                int headMarkerOffset = 0x40 + (LxmfSubFile.SUBFILE_HEADMARKER_LENGTH * fileIndex);
                var subFile = new LxmfSubFile(headMarkerOffset, totalFilesSize, ref bytes, SubFileParseParams);
                SubFiles.Add(subFile);
                totalFilesSize += (int)(subFile.DataLength);
                Console.WriteLine($"{fileIndex + 1}/{fileCount}");
            }
        }

        
        protected LxmfSubFile GetSubFile(int headMarkerOffset, int priorSize, ref byte[] parentBytes, int parentBytesLength)
        {
            LxmfSubFile subFile = new LxmfSubFile();
            for (int off = 0; off < subFile.HeadMarker.Length; off++)
            {
                subFile.HeadMarker[off] = parentBytes[headMarkerOffset + off];
            }

            var startOffset = EndianHelper.FromBytes<UInt32>(subFile.HeadMarker, 0x0C);

            var length1 = EndianHelper.FromBytes<UInt32>(subFile.HeadMarker, 0x0C);
            var length2 = EndianHelper.FromBytes<UInt32>(subFile.HeadMarker, 0x1C);
            if (length1 != length2)
                throw new Exception("the two file lengths are different for some reason...oh no");
            uint dataLength = Math.Max(length1, length2); //length1;
            subFile.Data = new byte[dataLength];
            
            //parentBytes.CopyTo(Data, StartOffset);
            for (int index = 0; index < dataLength; index++)
            {
                subFile.Data[index] = parentBytes[index + startOffset];
            }

            
            int nameOffset = EndianHelper.FromBytes<Int32>(subFile.HeadMarker, 0x14);
            
            subFile.EntryName = EndianHelper.StringFromBytes(parentBytes, (uint)nameOffset);
            return subFile;
        }

        protected override byte[] GetHeaderBytes()
        {
            byte[] b = EndianHelper.ToBytes(SubFiles.Count);
            return new byte[]
            {
                0x46, 0x4D, 0x58, 0x4C, 0x01, 0x01, 0x01, 0x00, b[0], b[1], b[2], b[3], 0x00, 0x00, 0x00, 0x20,
                0x00, 0x00, 0x00, 0x0A, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
            };
        }

        protected override List<byte> GetFooterEntryForSubFile(ILxmfSubFile file)
        {
            var nameBytes = base.GetFooterEntryForSubFile(file);
            
            while (nameBytes.Count < 0x40)
                nameBytes.Add(0x00);
            
            return nameBytes;
        }

        /*public byte[] ToBytes()
        {
            int subFileCount = SubFiles.Count;
            byte[] subFileCountBytes = EndianHelper.GetBytes(subFileCount);
            byte[] headerBytes
             = new byte[]
            {
                0x46, 0x4D, 0x58, 0x4C, 0x01, 0x01, 0x01, 0x00, subFileCountBytes[0], subFileCountBytes[1], subFileCountBytes[2], subFileCountBytes[3], 0x00, 0x00, 0x00, 0x20,
                0x00, 0x00, 0x04, 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,         0x00, 0x00, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,         0x00, 0x00, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,         0x00, 0x00, 0x00, 0x00, 0x00,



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
                

                subFileOffsetTableL.AddRange(LxmfFile.FOUR_ZEROS);

                byte[] length = EndianHelper.GetBytes(file.DataLength);
                subFileOffsetTableL.AddRange(length);
                
                subFileOffsetTableL.AddRange(LxmfFile.FOUR_ZEROS);

                int dataStart = offsetToData + dataWrittenThusFar; //headerBytes.Length + subFileDataPrecedingLengths[fileIndex];
                subFileOffsetTableL.AddRange(EndianHelper.GetBytes(dataStart));
                dataWrittenThusFar += file.DataLength;
                
                subFileOffsetTableL.AddRange(LxmfFile.FOUR_ZEROS);
                
                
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

            return outBytes.ToArray();
        }*/
    }
}