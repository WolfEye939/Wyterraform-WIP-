using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CosmoLib.zLxmf
{
    public class LxmfSubFile : ILxmfSubFile
    {
        public const int SUBFILE_HEADMARKER_LENGTH = 0x20;
        public byte[] HeadMarker
        {
            get;
            protected set;
        } = new byte[SUBFILE_HEADMARKER_LENGTH];

        public readonly uint StartOffset = 0;
        /*public int NameOffset
        {
            get;
            protected set;
        } = -1;*/

        public byte[] Data
        {
            get;
            set;
        }// = new byte[0];

        public uint DataLength
        {
            get => (uint)(Data.Length);
        }

        public string EntryName
        {
            get;
            set;
        } = string.Empty;

        public string ContentOutputName
        {
            get;
            protected set;
        } = string.Empty;
        
        internal LxmfSubFile()
        { }
        internal LxmfSubFile(string path, string entryName)
            : this(File.ReadAllBytes(path), entryName)
        {
            /*Data = File.ReadAllBytes(path);
            EntryName = entryName;*/
        }

        public LxmfSubFile(byte[] bytes, string entryName)
        {
            Data = bytes;
            EntryName = entryName;
        }

        internal LxmfSubFile(int headMarkerOffset, int priorSize, ref byte[] parentBytes, LxmfSubFileParseParams parseParams)
        {
            for (int off = 0; off < HeadMarker.Length; off++)
            {
                HeadMarker[off] = parentBytes[headMarkerOffset + off];
            }

            var startOffset = EndianHelper.FromBytes<UInt32>(HeadMarker, (int)parseParams.OffsetToDataStart);

            List<uint> lengths = new List<uint>();
            var offsetsToDataLength = parseParams.OffsetsToDataLength;
            for (int i = 0; i < offsetsToDataLength.Length; i++)
            {
                lengths.Add(EndianHelper.FromBytes<UInt32>(HeadMarker, (int)offsetsToDataLength[i]));
            }
            //var length1 = EndianHelper.FromBytes<UInt32>(HeadMarker, 0x0C, 4);
            //var length2 = EndianHelper.FromBytes<UInt32>(HeadMarker, 0x1C, 4);
            /*if (length1 != length2)
                throw new Exception("the two file lengths are different for some reason...oh no");*/
            uint dataLength = lengths.Max(); //length1;
            Data = new byte[dataLength];
            
            //parentBytes.CopyTo(Data, StartOffset);
            for (int index = 0; index < dataLength; index++)
            {
                Data[index] = parentBytes[index + startOffset];
            }

            
            uint nameOffset = EndianHelper.FromBytes<UInt32>(HeadMarker, 0x14);
            
            EntryName = EndianHelper.StringFromBytes(parentBytes, nameOffset);
            ContentOutputName = EnsureContentOutputName();
        }
        internal LxmfSubFile(int headMarkerOffset, int priorSize, ref byte[] parentBytes, int parentBytesLength)
        {
            for (int off = 0; off < HeadMarker.Length; off++)
            {
                HeadMarker[off] = parentBytes[headMarkerOffset + off];
            }

            StartOffset = EndianHelper.FromBytes<uint>(HeadMarker, 0x0C);
            

            uint length1 = EndianHelper.FromBytes<uint>(HeadMarker, 0x18);
            uint length2 = EndianHelper.FromBytes<uint>(HeadMarker, 0x1C);
            if (length1 != length2)
            {
                //throw new Exception("the two file lengths are different for some reason...oh no");
            }
            uint dataLength = Math.Max(length1, length2); //length1;
            Data = new byte[dataLength];
            
            //parentBytes.CopyTo(Data, StartOffset);
            for (int index = 0; index < dataLength; index++)
            {
                Data[index] = parentBytes[index + StartOffset];
            }

            
            uint nameOffset = EndianHelper.FromBytes<uint>(HeadMarker, 0x14);
            
            string entryName = string.Empty;
            uint entryNameByteIndex = nameOffset;
            //List<byte> entryNameBytes = new List<byte>();
            byte entryNameByte = 0x01;
            
            
            while (true)
            {
                if (entryNameByteIndex >= parentBytesLength)
                    break; //should this throw?
                entryNameByte = parentBytes[entryNameByteIndex];
                if (entryNameByte == 0x00)
                    break;
                
                entryNameByteIndex++;
                //entryNameBytes.Add(entryNameByte);
                entryName += (char)entryNameByte;
            }
            
            //EntryName = BitConverter.ToChar(entryNameBytes.ToArray());
            EntryName = entryName;
            
            ContentOutputName = EnsureContentOutputName();
        }

        string EnsureContentOutputName()
            => EntryName.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);

        public List<byte> GetEntryNameBytes()
        {
            List<byte> bytes = new List<byte>();
            foreach (char c in EntryName)
            {
                char ch = c;
                if (ch == '\\')
                    ch = '/';
                bytes.Add((byte)ch);
            }
            bytes.Add(0x00);

            return bytes;
        }
    }

    public class LxmfSubFileParseParams
    {
        public UInt32 OffsetToDataStart
        {
            get;
            set;
        } = 0x0C;

        public UInt32[] OffsetsToDataLength
        {
            get;
            set;
        }

        public UInt32 OffsetToEntryName
        {
            get;
            set;
        } = 0x14;
    }
}