using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace CosmoLib
{
    public static class OldEndianHelper
    {
        static readonly bool OnLittleEndian = BitConverter.IsLittleEndian;
        
        public static T FromBytes<T>(byte[] value, int startIndex)
            => FromBytes<T>(value, (uint)startIndex);
        public static T FromBytes<T>(byte[] value, uint startIndex)
            => FromBytes<T>(value, startIndex, 4);
        public static T FromBytes<T>(byte[] value, int startIndex, int size)
            => FromBytes<T>(value, (uint)startIndex, (uint)size);
        public static T FromBytes<T>(byte[] value, uint startIndex, uint size)
        {
            var method = typeof(BitConverter).GetMethod("To" + typeof(T).Name, new Type[] { typeof(byte[]), typeof(int) });
            Func<byte[], uint, T> func = (bytes, startIndex) => 
            {
                var result = method.Invoke(null,
                new object[] { bytes, (int)startIndex });
                return (T)result;
            };
            return FromBytes<T>(value, startIndex, size, func);
        }

        public static T FromBytes<T>(byte[] value, int startIndex, int size, Func<byte[], int, T> func)
        {
            //uint ustart = (uint)startIndex;
            Func<byte[], uint, T> uintFunc = (val, start) => func(val, (int)start);
            
            return FromBytes<T>(value, (uint)startIndex, (uint)size, uintFunc);
        }
        public static T FromBytes<T>(byte[] value, uint startIndex, uint size, Func<byte[], uint, T> func)
        {
            var ret = func(value, startIndex);
            if (!OnLittleEndian)
                return ret; //BitConverter.ToUInt32(value, startIndex);
            
            uint tSize = size; //Marshal.SizeOf(typeof(T));
            byte[] bytes = new byte[tSize];
            uint tEnd = startIndex + tSize;
            for (uint i = 0; i < tSize; i++)
            {
                uint revIndex = (tEnd - i) - 1;
                bytes[i] = value[revIndex];
            }
            return func(bytes, 0);
            /*{
                value[startIndex + 3],
                value[startIndex + 2],
                value[startIndex + 1],
                value[startIndex],
            };
            return func(bytes, 0); //BitConverter.ToUInt32(bytes);* /
            return ret.Reverse().ToArray();*/
        }
        public static uint Uint32FromBytes(byte[] value, int startIndex)
            => FromBytes<uint>(value, startIndex, 4, BitConverter.ToUInt32);
            /*if (!OnLittleEndian)
                return BitConverter.ToUInt32(value, startIndex);
            
            byte[] bytes = 
            {
                value[startIndex + 3],
                value[startIndex + 2],
                value[startIndex + 1],
                value[startIndex],
            };
            return BitConverter.ToUInt32(bytes);
        }*/
        
        public static byte[] GetBytes(dynamic value)
        {
            IEnumerable<byte> raw = BitConverter.GetBytes(value);
            if (OnLittleEndian)
                raw = raw.Reverse();
            if (raw.Count() > 4)
                raw = raw.Take(4);
            
            return raw.ToArray();

        }

        public static string StringFromBytes(byte[] bytes, uint startOffset)
        {
            var currentIndex = startOffset;
            string ret = string.Empty;
            byte currentByte = 0x01;
            while (true)
            {
                if (currentIndex >= bytes.Length)
                    break; //should this throw?
                currentByte = bytes[currentIndex];
                if (currentByte == 0x00)
                    break;
                
                currentIndex++;
                //currentBytes.Add(currentByte);
                ret += (char)currentByte;
            }
            return ret;
        }
    }
}
