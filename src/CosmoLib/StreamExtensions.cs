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
    public static class StreamExtensions
    {
        /*public static byte[] ReadBytes(this Stream stream, int count)
        {
            int[] bytes = new int[count];
            for (int i = 0; i < count; i++)
            {
                bytes[i] = stream.ReadByte();
            }
        }*/

        public static int ReadBytes(this Stream stream, int offset, int count, out byte[] bytes)
        {
            bytes = new byte[count];
            stream.Position = offset;
            return stream.Read(bytes, 0, count);
        }

        public static byte[] ReadBytes(this Stream stream, int offset, int count)
        {
            stream.ReadBytes(offset, count, out byte[] ret);
            return ret;
        }

        public static T GetFromSeq<T>(this Stream stream, int offset)
        {
            int typeSize = Marshal.SizeOf<T>();
            //Debug.WriteLine($"{nameof(offset)}: {offset}\n{nameof(typeSize)}: {typeSize}");
            byte[] bytes = stream.ReadBytes(offset, typeSize);
            return EndianHelper.FromBytes<T>(bytes, 0);
        }

        public static void WriteToSeq<T>(this Stream stream, int offset, T value)
        {
            byte[] bytes = EndianHelper.ToBytes(value);
            /*var streamLength = stream.Length;
            var requiredLength = offset + bytes.Length;
            
            if (streamLength < requiredLength)
                stream.SetLength(requiredLength);*/
            
            stream.Position = offset;
            
            for (int i = 0; i < bytes.Length; i++)
            {
                stream.WriteByte(bytes[i]);
            }
        }

        public static string GetString(this Stream stream, int offset)
        {
            stream.Position = offset;
            string ret = string.Empty;
            byte currentByte = 0x01;
            while (true)
            {
                int nextReadByte = stream.ReadByte();
                if (nextReadByte == -1)
                    break;
                currentByte = (byte)nextReadByte;
                
                if (currentByte == 0x00)
                    break;
                else
                    ret += (char)currentByte;
            }
            
            if (currentByte == 0x00)
                stream.Seek(-1, SeekOrigin.Current);
            
            return ret;
        }

        public static void WriteString(this Stream stream, long offset, string value, bool zeroTerminate)
        {
            var bytes = EndianHelper.StringToBytes(value, zeroTerminate).ToArray();
            /*var streamLength = stream.Length;
            var requiredLength = offset + bytes.Length;
            
            if (streamLength < requiredLength)
                stream.SetLength(requiredLength);*/
            
            stream.Position = offset;
            //stream.Write(bytes, 0, bytes.Length);
            
            int byteCount = bytes.Length;
            for (int i = 0; i < byteCount; i++)
            {
                stream.WriteByte(bytes[i]);
            }

            /*if (zeroTerminate)
                stream.WriteByte(0x00);*/
        }
    }
}