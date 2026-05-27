#if HIT_NOPE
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
    public static class HitFileTest
    {
        /*public static void ToObjTest(string inPath, string outPath)
        {
            if (File.Exists(outPath))
                File.Delete(outPath);
            File.Create(outPath).Close();


            byte[] bytes = File.ReadAllBytes(inPath);
            /*int start = 0x13CC0;
            int length = 0x936;* /
            /*int start = 0xA46F0;
            int length = 0x13CC0;* /
            int start = 0x13450;
            //int nextStart = 0xCD110
            int length = 0xA4618;
            
            
            length = (int)(length / 4);
            length *= 4;
            /*int quarterLength = length / 4;
            while ((0x936 / 4.0) != quarterLength)
            {
                length--;
                quarterLength = length / 4;
            }* /
            var vertices = SubMesh(ref bytes, start, length);
            foreach (var vertex in vertices)
            {
                string objLine = vertex.ToObjLine();
                File.AppendAllLines(outPath, new[] { objLine });
            }
        }*/

        const uint VERTEX_FLOAT_COUNT = 4;
        const uint HEAD_SUBMESHES_START_OFFSET = 0x50;
        const uint HEAD_SUBMESH_PART_LENGTH = 0x30;
        public static void ToObj(string inPath, string outPath)
        {


            byte[] bytes = File.ReadAllBytes(inPath);
            ////////var submeshesHeadEnd = EndianHelper.FromBytes<UInt32>(bytes, 0x0C);
            var submeshCount = Math.Max((UInt32)2, EndianHelper.FromBytes<UInt32>(bytes, 0x28));
            
            uint submeshesHeadStart = EndianHelper.FromBytes<UInt32>(bytes, 0x14);
            
            //var submeshHeadCount = EndianHelper.FromBytes<UInt32>(bytes, 0x04) + EndianHelper.FromBytes<UInt32>(bytes, 0x10);
            //var submeshesHeadEnd = (submeshHeadCount * HEAD_SUBMESH_PART_LENGTH) + HEAD_SUBMESHES_START_OFFSET;
            //var submeshesHeadLength = submeshesHeadEnd - HEAD_SUBMESHES_START_OFFSET;
            //var submeshCount = submeshesHeadLength / HEAD_SUBMESH_PART_LENGTH;
            
            uint prevStart = 0;
            var byteCount = (uint)(bytes.Length);
            uint headByteIndex = submeshesHeadStart;

            List<string> writtenPaths = new List<string>();
            for (uint smIndex = 0; smIndex < submeshCount; smIndex++)
            ////////for (uint head = HEAD_SUBMESHES_START_OFFSET; head < submeshesHeadEnd; head += HEAD_SUBMESH_PART_LENGTH)
            {
                if (bytes[headByteIndex] == 0x00)
                {
                    //TODO: Figure out what to do once they start getting longer
                    /*smIndex--;
                    continue;*/
                    break;
                    //headByteIndex += HEAD_SUBMESH_PART_LENGTH;
                }

                List<string> fileLines = new List<string>();
                string submeshName = EndianHelper.StringFromBytes(bytes, headByteIndex); // + (HEAD_SUBMESH_PART_LENGTH * 0));
                fileLines.Add($"o {submeshName}");
                
                

                var unk0 = EndianHelper.FromBytes<UInt32>(bytes, headByteIndex + 0x20);
                var unk1 = EndianHelper.FromBytes<UInt32>(bytes, headByteIndex + 0x24);
                var unk2 = EndianHelper.FromBytes<UInt32>(bytes, headByteIndex + 0x28);
                var unk3 = EndianHelper.FromBytes<UInt32>(bytes, headByteIndex + 0x2C);
                
                
                //3CD0
                //9A2A0
                var start = EndianHelper.FromBytes<UInt32>(bytes, (headByteIndex - HEAD_SUBMESH_PART_LENGTH) + 0x24); //Math.Min(unk1, unk2) + 0x10; //unk1;
                if (start == 0)
                    start = unk2;
                var end = unk1;
                /*var end = unk1; //EndianHelper.FromBytes<UInt32>(bytes, headByteIndex + HEAD_SUBMESH_PART_LENGTH + 0x24); //unk2; //start + Math.Min(unk1, unk2); //byteCount; //start + unk0; //Math.Min(byteCount, EndianHelper.FromBytes<UInt32>(bytes, head + HEAD_SUBMESH_PART_LENGTH + 0x24)); //(uint)bytes.Length; //start + unk1;
                if (prevStart == 0)
                {
                    start = EndianHelper.FromBytes<UInt32>(bytes, (submeshesHeadStart - HEAD_SUBMESH_PART_LENGTH) + 0x24);
                    prevStart = unk1;
                }
                else
                {
                    prevStart += end;
                }*/
                //var end = EndianHelper.FromBytes<UInt32>(bytes, head + HEAD_SUBMESH_PART_LENGTH + 0x24); //start + (unk0 * 12);
                //(unk2 - (unk0 + unk3));
                //length -= unk2;
                
                
                //length = (uint)(length / 4);
                //length *= 4;
                
                var unkBoth = unk3 - unk0;
                //start += unkBoth;
                //length -= unkBoth;
                
                //fileLines.Add($"  g {submeshName}");
                
                
                var (vertices, faces) = 
                    /*(submeshName == "WALL")
                    ? SubMesh(ref bytes, start, end, 1721)
                    : */SubMesh(ref bytes, start, end) //length)
                ;
                foreach (var vertex in vertices)
                {
                    string objLine = vertex.ToObjLine();
                    //File.AppendAllLines(outPath, new[] { objLine });
                    fileLines.Add($"{objLine}");
                }
#if HIT_FACES
                foreach (var face in faces)
                {
                    if (face.Vertices.Count() <= 0)
                        continue;
                    
                    string objLine = "f";
                    foreach (HitVertex vertex in face.Vertices)
                    {
                        objLine += " " + (vertices.IndexOf(vertex) + 1);
                    }
                    fileLines.Add(objLine);
                }
#endif                
                //fileLines.Add("  s off");
                //fileLines.Add("s 0");
                //fileLines.Add(string.Empty);
                string chunkOutPathNoExt = Path.Combine(outPath, submeshName);
                string chunkOutPath = chunkOutPathNoExt + ".obj";
                if (writtenPaths.Contains(chunkOutPath))
                {
                    int maxCount = 7;
                    int duplicateIndex = 2;
                    while (writtenPaths.Contains(chunkOutPath))
                    {
                        chunkOutPath = chunkOutPathNoExt + $"-({duplicateIndex})" + ".obj";
                        duplicateIndex++;
                        if (duplicateIndex > maxCount)
                        {
                            Debug.WriteLine("MAX COUNT REACHED");
                            chunkOutPath = chunkOutPathNoExt + $"--m-({duplicateIndex}-{writtenPaths.Count})" + ".obj";
                            break;
                        }
                        /*else
                            maxCount++;*/
                    }
                }
                writtenPaths.Add(chunkOutPath);
                
                if (File.Exists(chunkOutPath))
                    File.Delete(chunkOutPath);
                //File.Create(chunkOutPath).Close();
                File.WriteAllLines(chunkOutPath, fileLines);
                Console.WriteLine($"File '{Path.GetFileName(chunkOutPath)}' written");
                headByteIndex += HEAD_SUBMESH_PART_LENGTH;
            }
        }

        static (List<HitVertex>, List<HitFace>) SubMesh(ref byte[] bytes, uint start, uint end, long maxVertCount = -1)
        {
            List<HitVertex> vertices = new List<HitVertex>();
            List<HitFace> faces = new List<HitFace>();
            uint vertAxisIndex = 0;
            float x = 0;
            float y = 0;
            float z = 0;
            float w = 0;


            //uint end = start + length;
            //List<string> wavefront = new List<string>();
            bool foundBadVertex = false;
            List<HitVertex> faceUnk = new List<HitVertex>();
            for (uint byteIndex = start; byteIndex < end; byteIndex += 4)
            {
                
                if (vertAxisIndex >= VERTEX_FLOAT_COUNT)
                {
                    //wavefront.Add(vertLine);
                    /*File.AppendAllLines(outPath, new string[]
                    {
                        //string vertLine = 
                        $"v {x} {y} {z}"//;

                    });*/
                    //Debug.WriteLine(vertLine);
                    /*var newVertex = new HitVertex(x, y, z);
                    vertices.Add(newVertex);
                    Debug.WriteLine(newVertex.ToObjLine());*/

                    /*int invalidVertexCoords = 0;
                    if (MightNotActuallyBeFloat(x, out int xNotFloat) && xNotFloat >= 3)
                        invalidVertexCoords++;

                    if (MightNotActuallyBeFloat(y, out int yNotFloat) && yNotFloat >= 3)
                        invalidVertexCoords++;
                    
                    if (MightNotActuallyBeFloat(z, out int zNotFloat) && zNotFloat >= 3)
                        invalidVertexCoords++;
                    
                    /*if (MightNotActuallyBeFloat(w), out int wNotFloat)
                        invalidVertexCoords++;* /
                    
                    
                    bool hasInvalidVertexCoords = invalidVertexCoords > 0;
                    if (hasInvalidVertexCoords && !foundBadVertex)
                    {
                        //Debug.WriteLine($"found bad vertex ({invalidVertexCoords}) at {byteIndex}");
                        if (invalidVertexCoords >= 3)
                            foundBadVertex = hasInvalidVertexCoords;
                    }
                    if (foundBadVertex)
                        break;*/
                    /*if (MightNotActuallyBeFloat(x) || MightNotActuallyBeFloat(y) || MightNotActuallyBeFloat(z)) // || MightNotActuallyBeFloat(w))
                    {
                        //Debug.WriteLine("FACE? VERTEX COUNT: " + faceUnk.Count);
                        //faceUnk.Clear();
                    }
                    else*/
                    {
                        var vertex = new HitVertex(x, y, z, w);
                        vertices.Add(vertex);
#if FACE_INVESTIGATE_HAX //!AUTO_FACE_TEST
                        if ((maxVertCount > 0) && (vertices.Count >= maxVertCount))
                        {
                            Debug.WriteLine($"STOPPED AT {vertices.Count} VERTICES");
                            Debug.WriteLine($"\tat byte {byteIndex} in range {start} - {end}");
                            break;
                        }
#elif !AUTO_FACE_TEST
                        //00 00 00 00 BF 80 00 00 00 00 00 00 00 00 00 00
                        
#else
                        if (!foundBadVertex)
                        {
                            faceUnk.Add(vertex);
                        }

                        /*if (faceUnk.Count >= 5)
                        {
                            var last2 = faceUnk.TakeLast(2).ToList();
                            var secondLast = last2.First();
                            var last = last2.Last();
                            if (
                                (secondLast.X == 0) && (secondLast.Y == 0) && (secondLast.Z == 0)
                                && (last.X == 0) && (last.Y == 0.5) && (last.Z == 0)
                                )
                            {
                                faceUnk.Remove(secondLast);
                                faceUnk.Remove(last);
                                
                                vertices.Remove(secondLast);
                                vertices.Remove(last);
                            */
                            if (faceUnk.Count >= 4)
                            {
                                faces.Add(new HitFace(faceUnk.ToArray()));
                                faceUnk.Clear();
                                /*if (foundBadVertex)
                                    break;*/
                            }
                            /*}
                        }*/
#endif
                    }
                    vertAxisIndex = 0;
                }
                
                bool tooFar = (byteIndex + 3) >= bytes.Length;

                if (vertAxisIndex < VERTEX_FLOAT_COUNT)
                {
                    if (!tooFar)
                    {
                        byte[] byteSeq = new[]
                        {
                            bytes[byteIndex + 3]
                            , bytes[byteIndex + 2]
                            , bytes[byteIndex + 1]
                            , bytes[byteIndex]
                        };
                        /*if (vertAxisIndex <= 1)
                        {*/
                            float axis = BitConverter.ToSingle(byteSeq, 0);
                            //if ((axis != 0) && (Math.Abs(axis) > 10000))
                            /*if (axis.ToString().Contains("E"))
                                axis = BitConverter.ToInt32(byteSeq, 0);*/
                            
                            if (vertAxisIndex == 0)
                                x = axis;
                            else if (vertAxisIndex == 1)
                                y = axis;
                            else if (vertAxisIndex == 2)
                                z = axis;
                            else if (vertAxisIndex == 3)
                                w = axis;
                        /*}
                        else if (vertAxisIndex == 2)
                        {
                            z = BitConverter.ToInt32(byteSeq, 0);
                        }*/
                    }
                    
                    vertAxisIndex++;
                    
                }
                if (tooFar)
                    continue;
                //Debug.WriteLine($"byteIndex: {byteIndex}");
            }
            
            /*foreach (HitVertex vertex in vertices)
            {
                wavefront.Add(
                    vertex.ToObjLine());
                /*
                    "v "
                    + vertex[0]
                    + " "
                    + vertex[1]
                    + " "
                    + vertex[2]
                    );* /
            }
            File.WriteAllLines(outPath, wavefront.ToArray());*/

            return (vertices, faces);
        }

        const string PROBABLY_NOT_A_FLOAT = "E";
        /*static bool MightNotActuallyBeFloat(float isThisReallyAFloat, out int ret)
        {
            var abs = Math.Abs(isThisReallyAFloat);

            ret = 0;
            
            if (abs != 0.5)
                ret++;
            
            if (ret > 0)
            {
                if ((abs > 0) && (abs < 1))
                    ret += 2;
            }

            if (ret >= 3)
                return true;
            
            return isThisReallyAFloat.ToString().Contains(PROBABLY_NOT_A_FLOAT, StringComparison.OrdinalIgnoreCase);
        }*/
    }


    public class HitVertex
    {
        public readonly float X = 0;
        public readonly float Y = 0;
        public readonly float Z = 0;
        public readonly float W = 0;
        public HitVertex(float x, float y, float z, float w)
        {
            X = x;
            Y = y;
            Z = z;
            W = w;
        }
        
        public string ToObjLine()
            => $"v {X} {Y} {Z} {W}";
    }

    public class HitFace
    {
        public readonly IEnumerable<HitVertex> Vertices = null;
        public HitFace(IEnumerable<HitVertex> vertices)
        {
            Vertices = vertices;
        }
    }
}
#endif