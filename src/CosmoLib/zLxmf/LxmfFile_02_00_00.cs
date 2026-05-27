using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CosmoLib.zLxmf
{
    public class LxmfFile_02_00_00 : LxmfFileBase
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

            
            int fileCount = EndianHelper.FromBytes<Int32>(bytes, 0x08);
            Console.WriteLine($"FILE COUNT: {fileCount}");
            int totalFilesSize = 0;
            for (int fileIndex = 0; fileIndex < fileCount; fileIndex++)
            {
                int headMarkerOffset = 0x40 + (LxmfSubFile.SUBFILE_HEADMARKER_LENGTH * fileIndex);
                var subFile = new LxmfSubFile(headMarkerOffset, totalFilesSize, ref bytes, length);
                SubFiles.Add(subFile);
                totalFilesSize += (int)(subFile.DataLength);
                Console.WriteLine($"{fileIndex + 1}/{fileCount}");
            }
        }

        
        
        protected override byte[] GetHeaderBytes()
        {
            byte[] subFileCountBytes = EndianHelper.ToBytes(SubFiles.Count);
            return new byte[]
            {
                0x46, 0x4D, 0x58, 0x4C, 0x02, 0x00, 0x00, 0x00, subFileCountBytes[0], subFileCountBytes[1], subFileCountBytes[2], subFileCountBytes[3], 0x00, 0x00, 0x00, 0x20, 
                0x00, 0x00, 0x04, 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,         0x00, 0x00, 0x00, 0x00, 0x00, 
                0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,         0x00, 0x00, 0x00, 0x00, 0x00, 
                0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,         0x00, 0x00, 0x00, 0x00, 0x00, 
                //, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00
                //, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x45, 0x80, 0x00, 0x00, 0x00, 0x00
                //, 0x00, 0x00, 0x09, 0xA0
            };
        }
    }
}