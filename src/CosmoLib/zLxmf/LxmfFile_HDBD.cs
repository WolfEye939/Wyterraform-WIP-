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
    public class LxmfFile_HDBD : LxmfFile_02_00_00
    {
        /*static readonly ReadOnlyCollection<byte> _LXHD_LXBD_MAGIC_BYTES;
        static readonly long _LXHD_LXBD_MAGIC_BYTE_COUNT;
        // = new Func<ReadOnlyCollection<byte>>(() =>
        static LxmfFile_HDBD()
        {
            List<byte> lxhd_lxbdMagic = new();
            foreach (char c in "LXHDLXBD")
            {
                lxhd_lxbdMagic.Add((byte)c);
            }
            
            _LXHD_LXBD_MAGIC_BYTES = lxhd_lxbdMagic.AsReadOnly();
            _LXHD_LXBD_MAGIC_BYTE_COUNT = _LXHD_LXBD_MAGIC_BYTES.LongCount();
        }

        static byte[] ArrayPairFromFilePair(byte[] lxhdBytes, byte[] lxbdBytes)
        {
            
            List<byte> ret = new();
            var head = _LXHD_LXBD_MAGIC_BYTES;
            
            //var headLenBytes = EndianHelper.GetBytes(head.LongCount());
            var lxhdLenBytes = EndianHelper.GetBytes(lxhdBytes.LongLength);
            Debug.WriteLine($"lxhdLenBytes: {lxhdLenBytes.Length}");
            ret.AddRange(lxhdLenBytes);
            ret.AddRange(lxhdBytes);
            ret.AddRange(lxbdBytes);
            
            return ret.ToArray();
        }
        public static ILxmfFile LoadFromPairBytes(byte[] lxhdBytes, byte[] lxbdBytes)
        {
            LxmfFile_HDBD ret = new();
            var array = ArrayPairFromFilePair(lxhdBytes, lxbdBytes);
            ret.LoadFromBytes(array);
            return ret;
        }*/
        byte[] _bdBytes = null;
        internal byte[] BdBytes
        {
            get => _bdBytes;
        }
        public override void LoadFromPairBytes(byte[] hdBytes, byte[] bdBytes)
        {
            _bdBytes = bdBytes;
            int length = bdBytes.Length;
            if (length < 0x64)
                throw new Exception("wtf that's too small lmao");
            
            long hdLength = hdBytes.Length;

            
            int fileCount = EndianHelper.FromBytes<Int32>(hdBytes, 0x08);
            Console.WriteLine($"FILE COUNT: {fileCount}");
            
            for (int fileIndex = 0; fileIndex < fileCount; fileIndex++)
            {
                int headMarkerOffset = 0x40 + (LxmfSubFile.SUBFILE_HEADMARKER_LENGTH * fileIndex);
                try
                {
                    uint nameOffset = EndianHelper.FromBytes<UInt32>(hdBytes, headMarkerOffset + 0x14);
                    string entryName = EndianHelper.StringFromBytes(hdBytes, nameOffset);
                    //hdBytes
                    uint dataStart = EndianHelper.FromBytes<UInt32>(hdBytes, headMarkerOffset + 0x04);
                    uint dataLength = EndianHelper.FromBytes<UInt32>(hdBytes, headMarkerOffset + 0x18);
                    
                    if (false)
                    {
                        var data = new byte[dataLength];
                        //var dataEnd = dataStart + dataLength;
                        for (uint i = 0; i < dataLength; i++)
                        {
                            data[i] = bdBytes[i + dataStart];
                        }
                        var subFile = new LxmfSubFile(data, entryName);
                        SubFiles.Add(subFile);
                    }
                    else
                    {
                        var subFile = new LxHdBdSubFile(this, entryName, dataStart, dataLength);
                        SubFiles.Add(subFile);
                    }
                    Console.WriteLine($"{fileIndex + 1}/{fileCount}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"EXCEPTION AT {fileIndex + 1}/{fileCount}: ");
                    Console.WriteLine(ex);
                }
            }
        }

        public override void LoadFromBytes(byte[] bytes)
            => throw new NotImplementedException();
    }
}