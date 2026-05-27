using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CosmoLib.Lxmf
{
    public class Lxmf_2_0_0_0 : ILxmfImpl
    {
        static readonly IReadOnlyList<byte> _SUBTYPE_MAGIC = new List<byte>()
        {
            0x02,
            0x00,
            0x00,
            0x00
        }.AsReadOnly();
        static readonly IReadOnlyList<byte> _SUBTYPE_HEADER_BOILERPLATE = new List<byte>()
        {
                                                                                    0x00, 0x00, 0x00, 0x20, 
            0x00, 0x00, 0x04, 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 
            0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 
            0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 
        }.AsReadOnly();

        const int _SUBFILES_TABLE_START = 0x40;
        const int _SUBFILES_TABLE_LENGTH_OFFSET = 0x08;
        const int _SUBFILE_TABLE_ENTRY_LENGTH = 0x20;
        
        internal Lxmf_2_0_0_0()
        { }


        public bool MatchMagic(byte[] subtypeMagic, int startIndex)
        {
            for (int i = 0; i < _SUBTYPE_MAGIC.Count; i++)
            {
                if (subtypeMagic[i + startIndex] != _SUBTYPE_MAGIC[i])
                    return false;
            }
            return true;
        }



        const int _SUBFILE_ENTRY_DATA_START_OFFSET = 0x0C;
        //const int _SUBFILE_ENTRY_DATA_START_OFFSET2 = 0x04;
        const int _SUBFILE_ENTRY_DATA_LENGTH_OFFSET = 0x18;
        const int _SUBFILE_ENTRY_DATA_LENGTH_OFFSET2 = 0x1C;
        const int _SUBFILE_ENTRY_NAME_OFFSET = 0x14;
        ILxmfSubFile GetSubFile(Stream stream, int index)
        {
            var entryOffset = _SUBFILES_TABLE_START + (_SUBFILE_TABLE_ENTRY_LENGTH * index);
            var dataStart = stream.GetFromSeq<Int32>(entryOffset + _SUBFILE_ENTRY_DATA_START_OFFSET);
            
            
            /*
            These two ints seemingly always have the same value...but I'm not sure if they have the same meaning.
            Read both just in case, and throw if they're different - with time, that will help identify any cases
            where they differ, which could shed light on their meanings.
            */
            var dataLength = stream.GetFromSeq<Int32>(entryOffset + _SUBFILE_ENTRY_DATA_LENGTH_OFFSET);
            var dataLength2 = stream.GetFromSeq<Int32>(entryOffset + _SUBFILE_ENTRY_DATA_LENGTH_OFFSET2);
            if (dataLength != dataLength2)
                throw new Exception($"Presumed dataLengths are different! ({dataLength}, {dataLength2})");
            
            var fileNameOffset = stream.GetFromSeq<Int32>(entryOffset + _SUBFILE_ENTRY_NAME_OFFSET);
            var fileName = stream.GetString(fileNameOffset);

            if (stream.ReadBytes(dataStart, dataLength, out byte[] data) != dataLength)
                throw new Exception("Length mismatch!");
            
            var ret = new LxmfSubFile(fileName, data);
            LxmfFile.DEBUG_RaiseSubFileEvent(ret, new DEBUG_SubFileEventArgs(dataStart));
            return ret;
        }



        public void Read(in LxmfFile file, in Stream stream)
        {
            var subfileCount = stream.GetFromSeq<Int32>(_SUBFILES_TABLE_LENGTH_OFFSET);
            for (int i = 0; i < subfileCount; i++)
            {
                var subFile = GetSubFile(stream, i);
                file.SubFiles.Add(subFile);
            }
        }

        public void Write(in LxmfFile file, in Stream stream)
        {
            var subtypeMagic = _SUBTYPE_MAGIC.ToArray();
            //stream.SetLength(subtypeMagic.Length);
            stream.Position = 4;
            stream.Write(subtypeMagic, 0, subtypeMagic.Length);
            
            var subFiles = file.SubFiles;
            var subFileCount = subFiles.Count;
            int totalDataStart = _SUBFILES_TABLE_START + (_SUBFILE_TABLE_ENTRY_LENGTH * subFileCount);
            
            List<byte> subFileNames = new List<byte>();
            List<int> subFileNameOffsets = new List<int>();
            int totalDataEnd = totalDataStart;

            stream.WriteToSeq<Int32>(_SUBFILES_TABLE_LENGTH_OFFSET, subFiles.Count);
            
            foreach (byte b in _SUBTYPE_HEADER_BOILERPLATE)
            {
                stream.WriteByte(b);
            }

            
            Debug.WriteLine($"{nameof(totalDataStart)}: " + totalDataStart.ToString("X"));
            Debug.WriteLine("LENGTH: " + stream.Length.ToString("X"));
            
            
            for (int i = 0; i < subFileCount; i++)
            {
                var subFile = subFiles[i];
                WriteSubFile(stream, subFile, i, ref totalDataEnd, ref subFileNames, out int nameOffsetInList);
                
                subFileNameOffsets.Add(nameOffsetInList);
            }

            for (int i = 0; i < subFileCount; i++)
            {
                var subFile = subFiles[i];
                WriteSubFile_Step2(stream, i, totalDataEnd, subFileNameOffsets[i]);
            }

            stream.Position = totalDataEnd;
            foreach (byte b in subFileNames)
            {
                stream.WriteByte(b);
            }

            /*
            for (int i = 0; i < subFileCount; i++)
            {
                var subFile = subFiles[i];
                WriteSubFileHeaderEntry(in stream, ref subFile, i);
            }

            int offsetToData = _SUBFILES_TABLE_START + (_SUBFILE_TABLE_ENTRY_LENGTH * Math.Max(0, subFileCount));
            for (int i = 0; i < subFileCount; i++)
            {
                WriteSubFileData(in stream, subFiles[i], i, ref offsetToData);
                //stream.SetLength(stream.Length + subFiles[i].DataLength);
            }
            stream.Position = offsetToData;

            for (int i = 0; i < subFileCount; i++)
            {
                WriteSubFileName(in stream, subFiles[i], i);
            }
            */
        }


        void WriteSubFileName(in Stream stream, ILxmfSubFile subFile, int index)
        {
            stream.Seek(0, SeekOrigin.End);
            int offsetToName = (int)stream.Position;
            stream.WriteString(stream.Position, subFile.FileName, true);
            
            stream.WriteToSeq<Int32>(
                _SUBFILES_TABLE_START + (_SUBFILE_TABLE_ENTRY_LENGTH * index) + _SUBFILE_ENTRY_NAME_OFFSET
                , offsetToName
            );
        }

        void WriteSubFileData(in Stream stream, ILxmfSubFile subFile, int index, ref int offsetToData)
        {
            int streamLength = (int)stream.Length;
            
            int dataLength = subFile.DataLength;
            
            stream.Position = offsetToData;
            ///*
            for (int i = 0; i < dataLength; i++)
            {
                stream.WriteByte(subFile.Data[i]);
            }
            //*/
            ///*
            stream.WriteToSeq<Int32>(
                _SUBFILES_TABLE_START + (_SUBFILE_TABLE_ENTRY_LENGTH * index) + _SUBFILE_ENTRY_DATA_START_OFFSET
                , offsetToData
            );
            //*/
            offsetToData += dataLength;
        }

        static readonly IReadOnlyList<byte> _DATA_START_PLACEHOLDER = new List<byte>()
        {
            0xCA,
            0xFE,
            0xD0,
            0x0D
        }.AsReadOnly();
        void WriteSubFileHeaderEntry(in Stream stream, ref ILxmfSubFile subFile, int index)
        {
            var entryOffset = _SUBFILES_TABLE_START + (_SUBFILE_TABLE_ENTRY_LENGTH * index);
            var entryEnd = entryOffset + _SUBFILE_TABLE_ENTRY_LENGTH;

            stream.Seek(entryOffset + _SUBFILE_ENTRY_DATA_START_OFFSET, SeekOrigin.Begin);
            //stream.WriteToSeq<Int32>(entryOffset + _SUBFILE_ENTRY_DATA_START_OFFSET, EndianHelper.ToBytes<Int32>(0));
            for (int i = 0; i < _DATA_START_PLACEHOLDER.Count; i++)
            {
                stream.WriteByte(_DATA_START_PLACEHOLDER[i]);
            }
            
            var dataLength = subFile.DataLength;
            
            stream.WriteToSeq<Int32>(entryOffset + _SUBFILE_ENTRY_DATA_LENGTH_OFFSET, dataLength);
            stream.WriteToSeq<Int32>(entryOffset + _SUBFILE_ENTRY_DATA_LENGTH_OFFSET2, dataLength);
        }
        
        void WriteSubFile(in Stream stream, ILxmfSubFile subFile, int index, ref int totalDataEnd, ref List<byte> subFileNames, out int nameOffsetInList)
        {
            var entryOffset = _SUBFILES_TABLE_START + (_SUBFILE_TABLE_ENTRY_LENGTH * index);
            var entryEnd = entryOffset + _SUBFILE_TABLE_ENTRY_LENGTH;

            stream.WriteToSeq<Int32>(entryOffset + _SUBFILE_ENTRY_DATA_START_OFFSET, totalDataEnd);
            //stream.WriteToSeq<Int32>(entryOffset + _SUBFILE_ENTRY_DATA_START_OFFSET2, totalDataEnd);
            
            var dataLength = subFile.DataLength;
            
            stream.WriteToSeq<Int32>(entryOffset + _SUBFILE_ENTRY_DATA_LENGTH_OFFSET, dataLength);
            stream.WriteToSeq<Int32>(entryOffset + _SUBFILE_ENTRY_DATA_LENGTH_OFFSET2, dataLength);
            
            
            stream.Position = totalDataEnd;
            stream.Write(subFile.Data, 0, dataLength);
            
            nameOffsetInList = subFileNames.Count;
            subFileNames.AddRange(EndianHelper.StringToBytes(subFile.FileName));

            totalDataEnd += dataLength;
        }

        void WriteSubFile_Step2(in Stream stream, int index, int totalDataEnd, int subFileNameOffset)
        {
            var entryOffset = _SUBFILES_TABLE_START + (_SUBFILE_TABLE_ENTRY_LENGTH * index);
            stream.WriteToSeq<Int32>(entryOffset + _SUBFILE_ENTRY_NAME_OFFSET, totalDataEnd + subFileNameOffset);
        }

        public ILxmfSubFile CreateFile(string path, byte[] data)
            => new LxmfSubFile(path, data);
    }

    public class DEBUG_SubFileEventArgs : EventArgs
    {
        public readonly int DataStartOffset;
        internal DEBUG_SubFileEventArgs(int dataStart)
        {
            DataStartOffset = dataStart;
        }
    }
}