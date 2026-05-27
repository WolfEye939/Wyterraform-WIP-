using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CosmoLib
{
    public class HitVertex
    {
        public readonly float X = 0;
        public readonly float Y = 0;
        public readonly float Z = 0;
        public readonly float W = 0;
        
        public HitVertex(float x, float y, float z)
            : this(x, y, z, 0)
        { }
        public HitVertex(float x, float y, float z, float w)
        {
            X = x;
            Y = y;
            Z = z;
            W = w;
        }

        static readonly uint _AXIS_GAP = sizeof(Single);
        internal static HitVertex FromBytes(byte[] bytes, long offset, bool w = false)
        {
            var x = (float)(Math.Round(EndianHelper.FromBytes<Single>(bytes, offset + (_AXIS_GAP * 0)), 5));
            var y = (float)(Math.Round(EndianHelper.FromBytes<Single>(bytes, offset + (_AXIS_GAP * 1)), 5));
            var z = (float)(Math.Round(EndianHelper.FromBytes<Single>(bytes, offset + (_AXIS_GAP * 2)), 5));
            return w
                ? new HitVertex(x, y, z,
                    (float)(Math.Round(EndianHelper.FromBytes<Single>(bytes, offset + (_AXIS_GAP * 3)), 5))
                )
                : new HitVertex(x, y, z);
        }
        
        public string ToObjLine()
            => $"v {X} {Y} {Z} {W}";
        
        public bool IsValid
        {
            get
            {
                if (Math.Abs(X) < 1.1)
                    return false;
                
                if (Math.Abs(Y) < 1.1)
                    return false;
                
                if (Math.Abs(Z) < 1.1)
                    return false;

                if (ToObjLine().Contains("E"))
                    return false;
                
                return true;
            }
        }

        public IEnumerable<byte> ToHitData(int fourth = -1)
        {
            var xBytes = EndianHelper.ToBytes<Single>((float)Math.Round(X, 5));
            var yBytes = EndianHelper.ToBytes<Single>((float)Math.Round(Y, 5));
            var zBytes = EndianHelper.ToBytes<Single>((float)Math.Round(Z, 5));
            
            List<byte> retBytes = new List<byte>();
            retBytes.AddRange(xBytes);
            retBytes.AddRange(yBytes);
            retBytes.AddRange(zBytes);
            if (fourth == 0)
                retBytes.AddRange(xBytes);
            else if (fourth == 1)
                retBytes.AddRange(yBytes);
            else if (fourth == 2)
                retBytes.AddRange(zBytes);
            return retBytes;
        }
    }
}