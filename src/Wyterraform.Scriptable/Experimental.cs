using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CosmoLib;
using CosmoLib.Lxmf;

namespace Wyterraform.Scriptable
{
    public static partial class CommandLine
    {
        static bool EntryPoint_Experimental(string desiredAction, string[] args)
        {
            if (desiredAction == "stream-thing")
            {
                string thingPath = "./DB/thing.bin";
                if (File.Exists(thingPath))
                    File.Delete(thingPath);
                
                File.WriteAllBytes(thingPath, new byte[]
                {
                    0x10,
                    0x11,
                    0x12,
                    0x13,
                    0x14,
                    0x15,
                    0x16,
                    0x17,
                    0x18
                });
                
                using (Stream thingStream = File.OpenWrite(thingPath))
                {
                    thingStream.Position = 2;
                    thingStream.WriteByte(0x40);
                }
            }
            else if (desiredAction == "new-lxmf")
            {
                LxmfFile.DEBUG_SubFileEvent += Original_SubFile;

                string dbDir = args.Last();
                string lxmfOriginal = Path.Combine(dbDir, "DB-orig.LXMF");
                string lxmfContentDir = Path.Combine(dbDir, "-DB.LXMF.content");
                string lxmfContentUnpackedList = Path.Combine(lxmfContentDir, LxmfCLI2.CONTENT_LIST_NAME);
                string lxmfRepacked = Path.Combine(dbDir, "DB.LXMF");
                
                Debug.WriteLine($"'{lxmfOriginal}'\n'{lxmfContentDir}'\n'{lxmfRepacked}'");
                

                Debug.WriteLine("UNPACKING...");
                if (Directory.Exists(lxmfContentDir))
                {
                    Directory.Delete(lxmfContentDir, true);
                }

                if (File.Exists(lxmfRepacked))
                {
                    File.Delete(lxmfRepacked);
                }
                
                LxmfCLI2.UnpackLxmf(lxmfOriginal, lxmfContentDir);
                
                LxmfFile.DEBUG_SubFileEvent -= Original_SubFile;
                



                Debug.WriteLine("REPACKING...");
                LxmfFile.DEBUG_SubFileEvent += Repacked_SubFile;
                
                LxmfCLI2.PackLxmf(lxmfContentUnpackedList, lxmfRepacked);

                
                Debug.WriteLine("VALIDATING...");
                if (!LxmfFile.TryOpenFile(lxmfRepacked, out LxmfFile repackedLxmfFile)) //, true))
                    ; //throw new();
                
                LxmfFile.DEBUG_SubFileEvent -= Repacked_SubFile;
                

                PrintEquality("File sizes", File.ReadAllBytes(lxmfOriginal).Length, File.ReadAllBytes(lxmfRepacked).Length);
                PrintEquality("First offsets", _original_FirstDataStart, _repacked_FirstDataStart);
                PrintEquality("Last offsets", _original_LastDataStart, _repacked_LastDataStart);
            }
            else if (desiredAction == "obj-to-hit-chunk")
            {
                string pathBaseBase = "from-obj/HIT_CUBE/";
                foreach (string naem in new string[] { "GROUND", "WALL" })
                {
                    string pathBase = Path.Combine(pathBaseBase, naem);
                    HitFile.WavefrontToChunk(
                        File.ReadAllText(pathBase + ".obj").Replace('\r', '\n').Split('\n', StringSplitOptions.RemoveEmptyEntries)
                        , pathBase + ".HIT_chunk"
                    );
                }
            }
            else if (desiredAction == "dump-string-table")
            {
                StringTable.Test(
                    "DB/TableTest/StringEngTable",
                    "DB/TableTest/out/"
                );
            }
            else
                return false;
            
            return true;
        }
        
        static int _original_FirstDataStart = -1;
        static int _original_LastDataStart = -1;
        static void Original_SubFile(object sender, DEBUG_SubFileEventArgs e)
        {
            _original_LastDataStart = e.DataStartOffset;
            
            if (_original_FirstDataStart == -1)
                _original_FirstDataStart = _original_LastDataStart;
        }

        static int _repacked_FirstDataStart = -1;
        static int _repacked_LastDataStart = -1;
        static void Repacked_SubFile(object sender, DEBUG_SubFileEventArgs e)
        {
            _repacked_LastDataStart = e.DataStartOffset;

            if (_repacked_FirstDataStart == -1)
                _repacked_FirstDataStart = _repacked_LastDataStart;
        }

        static void PrintEquality(string label, int first, int last)
        {
            string equality = (first == last)
                ? "=="
                : "!="
            ;
            Debug.WriteLine($"{label}: ({first} {equality} {last})");
        }
    }
}