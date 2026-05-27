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
    partial class HitFile
    {
        const string _OBJ_VERTEX = "v ";
        const string _OBJ_FACE = "f ";
        public static void WavefrontToChunk(string[] objLines, string outPath)
        {
            Debug.WriteLine(outPath);
            List<HitVertex> vertices = new List<HitVertex>();
            List<HitFace> faces = new List<HitFace>();

            foreach (string line in objLines)
            {
                if (line.StartsWith(_OBJ_VERTEX))
                {
                    string[] vertexCoords = line.Substring(_OBJ_VERTEX.Length).Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    if
                    (
                        float.TryParse(vertexCoords[0], out float x)
                        &&
                        float.TryParse(vertexCoords[1], out float y)
                        &&
                        float.TryParse(vertexCoords[2], out float z)
                    )
                    {
                        vertices.Add(new HitVertex(
                            (float)Math.Round(x, 5),
                            (float)Math.Round(y, 5),
                            (float)Math.Round(z, 5)));
                        Debug.WriteLine($"vertex added for '{line}'");
                    }
                    else
                        Debug.WriteLine($"Line '{line}' was a vertex, but could not be added as one");
                }
                else
                    Debug.WriteLine($"Line '{line}' WAS NOT A VERTEX????");
            }

            foreach (string line in objLines)
            {
                if (line.StartsWith(_OBJ_FACE))
                {
                    string[] faceVertexIndices = line.Substring(_OBJ_FACE.Length).Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    if
                    (
                        TryParseIntEx(faceVertexIndices[0], out int xIndex)
                        &&
                        TryParseIntEx(faceVertexIndices[1], out int yIndex)
                        &&
                        TryParseIntEx(faceVertexIndices[2], out int zIndex)
                    )
                    {
                        faces.Add(new HitFace(vertices[xIndex], vertices[yIndex], vertices[zIndex]));
                    }
                }
            }
            
            
            List<byte> chunkBytes = new List<byte>();
            foreach (var face in faces)
            {
                chunkBytes.AddRange(face.ToHitData());
            }
            File.WriteAllBytes(outPath, chunkBytes.ToArray());
        }

        static bool TryParseIntEx(string str, out int val)
        {
            string str2 = str;
            if (str2.Contains('/'))
            {
                str2 = str2.Split('/').First();
            }

            if (int.TryParse(str2, out int rawVal))
            {
                val = rawVal - 1;
                return true;
            }
            else
            {
                val = -1;
                return false;
            }
        }
    }
}