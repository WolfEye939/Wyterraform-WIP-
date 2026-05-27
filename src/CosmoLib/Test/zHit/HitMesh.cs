#if HIT_NOPE
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace CosmoLib
{
    public static class HitMeshTest
    {
        public static string[] ToWavefront(IEnumerable<byte> bytes)
            => ToWavefront<Single>(bytes);

        public static string[] ToWavefront<T>(IEnumerable<byte> bytes)
        {
            byte[] inBytes = bytes.ToArray();
            int typeSize = Marshal.SizeOf<T>();
            Console.WriteLine($"typeSize: {typeSize}");
            if (typeSize <= 0)
            {
                Console.Write("size failed");
                return null;
            }
            double typeSizeD = (double)typeSize;

            int vertLength = inBytes.Length;
            double typeRem = 0;
            vertLength++;
            do
            {
                vertLength--;
                typeRem = (vertLength % typeSizeD);
                Console.WriteLine($"typeRem: {typeRem}");
            }
            while (typeRem != 0);
            //return null;
            //((vertLength / typeSizeD) != (vertLength / typeSize))
            /*vertLength = Math.Min
            (
                vertLength
                ,
                (int)(((int)(vertLength / typeSizeD)) * typeSize)
            );*/

            List<double> axes = new List<double>();
            List<Vertex> vertices = new List<Vertex>();
            
            var method = typeof(BitConverter).GetMethod("To" + typeof(T).Name
            //,  BindingFlags.Static | BindingFlags.Public
            //, CallingConventions.Any
            , new Type[] { typeof(byte[]), typeof(int) });
            Func<byte[], int, T> func = (bytes, startIndex) => (T)method.Invoke(null,
                new object[] { bytes, startIndex }
            );
            for (int i = 0; i < vertLength; i += typeSize)
            {
                //int i = vertIndex; * 3;
                //System.Reflection.
                var val = OldEndianHelper.FromBytes<T>(inBytes, i, typeSize, func); //BitConverter.ToInt32(inBytes, i);
                double dbVal = Convert.ToDouble(val);
                //double dbVal = (double)((object)val);
                axes.Add(dbVal);
                Console.WriteLine($"number: {val}");
                if (axes.Count >= 3)
                {
                    vertices.Add(new Vertex(axes[0], axes[1], axes[2]));
                    Console.WriteLine($"vertex: {axes[0]}, {axes[1]}, {axes[2]}");
                    axes.Clear();
                }
            }
            Console.WriteLine($"typeSize: {typeSize}");

            string[] ret = new string[vertices.Count];
            for (int i = 0; i < vertices.Count; i++)
            {
                Vertex vertex = vertices[i];
                ret[i] = $"v {vertex}";
            }

            return ret;
        }

        static readonly int MAX_INT_STR_LENGTH = int.MaxValue.ToString().Length;
        public static string[] ToTable(byte[] bytes)
        {
            List<string> ret = new List<string>()
            {
                "byte[]\t\t\t\tType?\t\tInt32				Float"
            };
            List<byte> extraBytes = new List<byte>();
            int length = bytes.Length;
            while ((length % 4.0) != 0)
            {
                length--;
            }
            int lengthGap = bytes.Length - length;

            for (int i = 0; i < length; i += 4)
            {
                int intVal = OldEndianHelper.FromBytes(bytes, i, 4, BitConverter.ToInt32);
                float flVal = OldEndianHelper.FromBytes(bytes, i, 4, BitConverter.ToSingle);
                string intStr = intVal.ToString();
                while (intStr.Length < MAX_INT_STR_LENGTH)
                {
                    intStr += ' ';
                }

                string flStr = flVal.ToString();
                while (flStr.Length < 20)
                {
                    flStr += ' ';
                }

                ret.Add(
                    $"{ByteToHexStr(bytes[i])} {ByteToHexStr(bytes[i + 1])} {ByteToHexStr(bytes[i + 2])} {ByteToHexStr(bytes[i + 3])}"
                + $"\t\t\tUNKN\t\t{intStr}"
                + $"\t\t\t{flStr}"
                );
            }
            if (lengthGap > 0)
            {
                string extra = "EXTRA BYTES:";
                for (int i = 0; i < lengthGap; i++)
                {
                    extra += " " + ByteToHexStr(bytes[bytes.Length - (lengthGap + i)]);
                }
                ret.Add(extra);
            }
            return ret.ToArray();
        }

        static string ByteToHexStr(byte val)
        {
            string ret = val.ToString("X2");
            while (ret.Length < 2)
                ret = $"0{ret}";
            
            return ret;
        }
    }

    internal class Vertex
    {
        readonly double _x = 0;
        readonly double _y = 0;
        readonly double _z = 0;
        public Vertex(double x, double y, double z = 0)
        {
            _x = x;
            _y = y;
            _z = z;
        }

        public override string ToString()
        {
            return $"{_x} {_y} {_z}";
        }
    }
}
#endif