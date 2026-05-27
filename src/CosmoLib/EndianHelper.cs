using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace CosmoLib
{
    public static class EndianHelper
    {
        static readonly bool OnLittleEndian = BitConverter.IsLittleEndian;
        
        public static T FromBytes<T>(byte[] value, long startIndex)
            => FromBytes<T>(value, (ulong)startIndex);
        public static T FromBytes<T>(byte[] value, ulong startIndex)
            => FromBytes<T>(value, startIndex, (ulong)Marshal.SizeOf<T>());
        
        
        static T FromBytes<T>(byte[] value, ulong startIndex, ulong size)
        {
            var method = typeof(BitConverter).GetMethod("To" + typeof(T).Name, new Type[] { typeof(byte[]), typeof(int) });
            Func<byte[], ulong, T> func = (bytes, startIndex) => 
            {
                var result = method.Invoke(null,
                new object[] { bytes, (int)startIndex });
                return (T)result;
            };
            return FromBytes<T>(value, startIndex, size, func);
        }

        public static T FromBytes<T>(byte[] value, long startIndex, long size, Func<byte[], long, T> func)
        {
            //ulong ustart = (ulong)startIndex;
            Func<byte[], ulong, T> ulongFunc = (val, start) => func(val, (long)start);
            
            return FromBytes<T>(value, (ulong)startIndex, (ulong)size, ulongFunc);
        }
        public static T FromBytes<T>(byte[] value, ulong startIndex, ulong size, Func<byte[], ulong, T> func)
        {
            var ret = func(value, startIndex);
            if (!OnLittleEndian)
                return ret; //BitConverter.ToULong32(value, startIndex);
            
            ulong tSize = size; //Marshal.SizeOf(typeof(T));
            byte[] bytes = new byte[tSize];
            ulong tEnd = startIndex + tSize;
            for (ulong i = 0; i < tSize; i++)
            {
                ulong revIndex = (tEnd - i) - 1;
                bytes[i] = value[revIndex];
            }
            return func(bytes, 0);
            /*{
                value[startIndex + 3],
                value[startIndex + 2],
                value[startIndex + 1],
                value[startIndex],
            };
            return func(bytes, 0); //BitConverter.ToULong32(bytes);* /
            return ret.Reverse().ToArray();*/
        }
        /*public static uint Uint32FromBytes(byte[] value, long startIndex)
            => FromBytes<ulong>(value, startIndex, 4, BitConverter.ToUInt64);*/
            /*if (!OnLittleEndian)
                return BitConverter.ToULong32(value, startIndex);
            
            byte[] bytes = 
            {
                value[startIndex + 3],
                value[startIndex + 2],
                value[startIndex + 1],
                value[startIndex],
            };
            return BitConverter.ToUInt32(bytes);
        }*/
        
        public static byte[] ToBytes(dynamic value)
        {
            IEnumerable<byte> raw = BitConverter.GetBytes(value);
            if (OnLittleEndian)
                raw = raw.Reverse();
            if (raw.Count() > 4)
                raw = raw.Take(4);
            
            return raw.ToArray();
        }

        public static byte[] ToBytes<T>(T value)
        {
            IEnumerable<byte> raw = BitConverter.GetBytes((dynamic)value);
            if (OnLittleEndian)
                raw = raw.Reverse();
            int typeSize = Marshal.SizeOf<T>();
            if (raw.Count() > typeSize)
                raw = raw.Take(typeSize);
            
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

        public static IEnumerable<byte> StringToBytes(string value, bool zeroTerminate = true)
        {
            List<byte> bytes = new List<byte>();
            foreach (char c in value)
            {
                char ch = c;
                bytes.Add((byte)ch);
            }
            
            if (zeroTerminate)
                bytes.Add(0x00);
            
            return bytes;
        }
    }
}
