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
    public class HitSubmesh
    {
        string _name = string.Empty;
        public string Name
        {
            get => _name;
            protected set => _name = value;
        }
        
        ObservableCollection<HitFace> _faces = new();
        public ObservableCollection<HitFace> Faces
        {
            get => _faces;
            internal set => _faces = value;
        }

        public HitSubmesh(string name)
        {
            Name = name;
        }


        internal void DumpToObjFile(string outPath)
        {
            List<string> fileLines = new List<string>();
            fileLines.Add($"o {Name}");
            
            long vertexCount = 1;

            foreach (var face in Faces)
            {
                face.ToObjLines(ref fileLines, ref vertexCount);
            }

            File.WriteAllLines(outPath, fileLines);
        }




        static HitSubmesh GetSubmesh(uint headByteIndex, ref byte[] bytes)
        {
            uint _ = headByteIndex;
            return GetSubmesh(ref bytes, ref _);
        }
        internal static HitSubmesh GetSubmesh(ref byte[] bytes, ref uint headByteIndex)
        {
            string submeshName = EndianHelper.StringFromBytes(bytes, headByteIndex); // + (HEAD_SUBMESH_PART_LENGTH * 0));
            
            

            var unk0 = EndianHelper.FromBytes<UInt32>(bytes, headByteIndex + 0x20);
            var unk1 = EndianHelper.FromBytes<UInt32>(bytes, headByteIndex + 0x24);
            var unk2 = EndianHelper.FromBytes<UInt32>(bytes, headByteIndex + 0x28);
            var unk3 = EndianHelper.FromBytes<UInt32>(bytes, headByteIndex + 0x2C);
            
            
            //3CD0
            //9A2A0
            /*var start = EndianHelper.FromBytes<UInt32>(bytes, (headByteIndex - HEAD_SUBMESH_PART_LENGTH) + 0x24); //Math.Min(unk1, unk2) + 0x10; //unk1;
            if (start == 0)
                start = unk2;
            var end = unk1;*/
            var start = unk1; //Math.Min(unk1, unk2);
            var faceCount = unk0; //Math.Max(unk1, unk2);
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
            
            
            var submesh = GetSubmeshGeometry(submeshName, ref bytes, start, faceCount);
            
            headByteIndex += HitFile.HEAD_SUBMESH_PART_LENGTH;
            
            
            /*if (submeshName != "WALL")
                submesh = null;*/
            
            
            return submesh;
        }
        
        
        static HitSubmesh GetSubmeshGeometry(string name, ref byte[] bytes, uint start, uint faceCount)
        {
            ObservableCollection<HitVertex> vertices = new();
            ObservableCollection<HitFace> faces = new();

            Debug.WriteLine($"{nameof(faceCount)}: {faceCount}");
            for (int i = 0; i < faceCount; i++)
            {
                var vertexDataStart = start + (i * HitFile.FACE_LENGTH);
                
                
                var vertex1 = HitVertex.FromBytes(bytes, vertexDataStart + 0x10);
                
                var vertex2 = HitVertex.FromBytes(bytes, vertexDataStart + 0x20);
                
                var vertex3 = HitVertex.FromBytes(bytes, vertexDataStart + 0x30);

                /*
                List<HitVertex> faceVerts = new List<HitVertex>()
                {
                    vertex1,
                    vertex2,
                    vertex3
                };
                var minX = faceVerts.Min(v => v.X);
                var minY = faceVerts.Min(v => v.Y);
                var minZ = faceVerts.Min(v => v.Z);

                var maxX = faceVerts.Max(v => v.X);
                var maxY = faceVerts.Max(v => v.Y);
                var maxZ = faceVerts.Max(v => v.Z);

                
                Debug.WriteLine("\n\nMin: ");
                Debug.WriteLine($"\t{faceVerts.IndexOf(faceVerts.First(v => v.X == minX))}");
                Debug.WriteLine($"\t{faceVerts.IndexOf(faceVerts.First(v => v.Y == minY))}");
                Debug.WriteLine($"\t{faceVerts.IndexOf(faceVerts.First(v => v.Z == minZ))}");
                
                Debug.WriteLine("\nMax: ");
                Debug.WriteLine($"\t{faceVerts.IndexOf(faceVerts.First(v => v.X == maxX))}");
                Debug.WriteLine($"\t{faceVerts.IndexOf(faceVerts.First(v => v.Y == maxY))}");
                Debug.WriteLine($"\t{faceVerts.IndexOf(faceVerts.First(v => v.Z == maxZ))}");
                */
                Debug.WriteLine("\n\nFACE: ");
                Debug.WriteLine(vertex1.ToObjLine());
                Debug.WriteLine(vertex2.ToObjLine());
                Debug.WriteLine(vertex3.ToObjLine());
                
                /*var vertex4 = (HitVertex)null;
                
                var vertex4Offset = vertexDataStart + 0x40;
                if (EndianHelper.FromBytes<Single>(bytes, vertex4Offset) != 0)
                    vertex4 = HitVertex.FromBytes(bytes, vertex4Offset);*/


                var face = new HitFace(
                    $"0x" + vertexDataStart.ToString("X")

                    , vertex1
                    , vertex2
                    , vertex3
                );
                /*if (vertex4 != null)
                    face.Vertices.Add(vertex4);*/
                
                faces.Add(face);
            }

            return new HitSubmesh(name)
            {
                Faces = faces
            };
        }


        static HitSubmesh zGetSubmeshGeometry(string name, ref byte[] bytes, uint start, uint end, long maxVertCount = -1)
        {
            ObservableCollection<HitVertex> vertices = new();
            ObservableCollection<HitFace> faces = new();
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
                
                if (vertAxisIndex >= HitFile.VERTEX_FLOAT_COUNT)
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
                        if (vertex.IsValid)
                            vertices.Add(vertex);
                        else
                        {
                            string offset = (start + byteIndex).ToString("X");
                            Debug.WriteLine($"Bad vertex at [{offset}]");
                            //if (vertices.Count > 0) break;
                            //foundBadVertex = true;
                            //faceUnk.Add(vertex);
                        }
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

                if (vertAxisIndex < HitFile.VERTEX_FLOAT_COUNT)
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

            return new HitSubmesh(name)
            {
                //Vertices = vertices,
                Faces = faces
            };
        }
    }
}