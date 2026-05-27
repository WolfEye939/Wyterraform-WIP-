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
    public class HitFace
    {
        ObservableCollection<HitVertex> _vertices = new ObservableCollection<HitVertex>()
        {
        };
        public ObservableCollection<HitVertex> Vertices
        {
            get => _vertices;
            internal set => _vertices = value;
        }
        
        readonly string _comment = null;
        public HitFace(string comment, params HitVertex[] vertices)
            : this(vertices)
        {
            _comment = comment;
        }
        public HitFace(params HitVertex[] vertices)
        {
            foreach (var vertex in vertices)
            {
                Vertices.Add(vertex);
            }
        }

        /*
        public string ToObjLine(in IList<HitVertex> verts)
        {
            string ret = "f";
            foreach (var vertex in Vertices)
            {
                ret += $" {verts.IndexOf(vertex) + 1}";
            }
            return ret;
        }
        */
        public void ToObjLines(ref List<string> fileLines, ref long vertexCount)
        {
            if (!(string.IsNullOrEmpty(_comment) || string.IsNullOrWhiteSpace(_comment)))
                fileLines.Add($"# {_comment}");
            string faceLine = "f";
            foreach (var vertex in Vertices)
            {
                fileLines.Add(vertex.ToObjLine());
                faceLine += $" {vertexCount}";
                //faceLine += $" {Vertices.IndexOf(vertex) + 1}";
                vertexCount++;
            }
            
            fileLines.Add(faceLine);
        }


        static readonly IReadOnlyList<byte> _FACE_START_BYTES = new List<byte>()
        {
            0x3F,
            0x00,
            0x00,
            0x00,
            0x3F,
            0x00,
            0x00,
            0x00,
            0x3F,
            0x00,
            0x00,
            0x00,
            0x3F,
            0x80,
            0x00,
            0x00,
        }.AsReadOnly();
        public IEnumerable<byte> ToHitData()
        {
            List<byte> bytes = new List<byte>(_FACE_START_BYTES);

            for (int i = 0; i < 3; i++)
            {
                bytes.AddRange(Vertices[i].ToHitData(i));
            }

            bytes.AddRange(_FACE_END_BYTES);
            Debug.Assert(bytes.Count == HitFile.FACE_LENGTH);
            return bytes;
        }


        static readonly IReadOnlyList<byte> _FACE_END_BYTES = new List<byte>()
        {
            0x00,
            0x00,
            0x00,
            0x00,
            0x3F,
            0x80,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
            0x40,
            0x40,
            0x00,
            0x00,
            0xBE,
            0x2E,
            0x0D,
            0xC9,
            0x00,
            0x00,
            0x00,
            0x00,
            0xBF,
            0x7C,
            0x46,
            0x5A,
            0x00,
            0x00,
            0x00,
            0x00,
            0xBF,
            0x6E,
            0x0E,
            0x1F,
            0x00,
            0x00,
            0x00,
            0x00,
            0x3E,
            0xBC,
            0x50,
            0xF0,
            0x00,
            0x00,
            0x00,
            0x00,
            0x3F,
            0x68,
            0x8B,
            0xBE,
            0x00,
            0x00,
            0x00,
            0x00,
            0x3E,
            0xD6,
            0x16,
            0x86,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
            0x00,
        }.AsReadOnly();
    }
}