using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CosmoLib;

namespace Wyterraform.Scriptable
{
    public static partial class CommandLine
    {
        public static bool EntryPoint(string[] args, bool requireExplicitCliMode, bool printExecutionTime, out int cliExitCode)
        {
            Console.WriteLine("COMMAND LINE: ");
            Console.WriteLine(Environment.CommandLine);
            Console.WriteLine(Process.GetCurrentProcess().MainModule.FileName);
            bool ret = false;
            
            cliExitCode = 0;
            if (args.Length <= 0)
            {
                ret = true;
            }
            else
            {
                string firstArg = GetArg(0, ref args);
                if (Help.IsHelpArg(firstArg))
                {
                    Help.PrintHelp();
                    ret = false;
                }
                else if (!requireExplicitCliMode)
                {
                    ret = EntryPoint_Internal(args);
                }
                /*else if (firstArg.StartsWith(_CLI_ACTION_ARG) && (firstArg.Length > _CLI_ACTION_ARG_LENGTH))
                {
                    ret = CLIMain_Internal(args.Skip(1).Prepend(firstArg.Substring(_CLI_ACTION_ARG_LENGTH)).ToArray());
                }*/
                else if (firstArg == Args.CLI_ACTION_ARG)
                {
                    ret = EntryPoint_Internal(args.Skip(1).ToArray());
                }
                else
                {
                    ret = false;
                }
            }


            if (printExecutionTime)
                Console.WriteLine("\nLAST RUN:\n" + DateTime.Now.ToLongDateString() + "\n" + DateTime.Now.ToLongTimeString());
            
            return ret;
        }

        static bool EntryPoint_Internal(string[] args)
        {
            string hdPath = null;
            string bdPath = null;

            string inPath = null;
            string outPath = null;

            int argCount = args.Length;
            Debug.WriteLine($"{nameof(argCount)}: {argCount}");
            if (argCount < 1)
            {
                Console.WriteLine("No action specified.");
                Help.PrintHelp();
                return false;
            }
            
            string desiredAction = args[0];
            if (desiredAction == "noop")
            {
                return false;
            }
            else if (desiredAction.StartsWith(Args.EXPERIMENTAL))
            {
                string desiredAction2 = desiredAction.Substring(Args.EXPERIMENTAL.Length);
                if (desiredAction2 == Args.CONVERT_HIT)
                    desiredAction = desiredAction2;
                else
                    return EntryPoint_Experimental(desiredAction2, args);
            }
            
            int extraArgsStart = 1;
            
            
            bool convertHit = desiredAction == Args.CONVERT_HIT;

            bool unpackLxmf = desiredAction == Args.UNPACK_LXMF;
            bool packLxmf = desiredAction == Args.PACK_LXMF;

            bool unpackLxHdBd = false;
            
            LxmfMode packMode = (LxmfMode)(-1);
            if (packLxmf || unpackLxmf)
            {
                if (LxmfCLI.TryParseLxmfMode(args[1], out LxmfMode mode))
                {
                    packMode = mode;
                    extraArgsStart++;
                    
                    if (unpackLxmf && (packMode == LxmfMode.H_HDBD))
                        unpackLxHdBd = true;
                }
                else if (packLxmf)
                    throw new();
                
            }
            else if (convertHit)
            {
                
            }
            else
            {
                //throw new($"'{desiredAction}' is not a recognized action.");
                return false;
            }
            
            

            for (int argIndex = extraArgsStart; argIndex < argCount; argIndex++)
            {
                string arg = GetArg(argIndex, ref args);
                if (arg == "-o")
                    outPath = GetArg(argIndex + 1, ref args);
                else if (arg == "-i")
                {
                    if (!unpackLxHdBd)
                        inPath = GetArg(argIndex + 1, ref args);
                    else
                    {
                        hdPath = GetArg(argIndex + 1, ref args);
                        bdPath = GetArg(argIndex + 2, ref args);
                        argIndex++;
                    }
                }
                else if (unpackLxHdBd && (arg == "-ihd"))
                    hdPath = GetArg(argIndex + 1, ref args);
                else if (unpackLxHdBd && (arg == "-ibd"))
                    bdPath = GetArg(argIndex + 1, ref args);
            }
            
            if (unpackLxHdBd)
            {
                hdPath = Path.GetFullPath(hdPath);
                Console.WriteLine($"hdPath: '{hdPath}'");
                
                bdPath = Path.GetFullPath(bdPath);
                Console.WriteLine($"bdPath: '{bdPath}'");
            }
            else
            {
                inPath = Path.GetFullPath(inPath);
                Console.WriteLine($"inPath: '{inPath}'");
            }
            
            
            if (unpackLxmf || convertHit)
            {
                EnsureOrInferOutPathDirectory(
                    inPath
                    , unpackLxmf ? ".content" : string.Empty
                    , ref outPath
                );
            }
            else
            {
                outPath = Path.GetFullPath(outPath);
                
                if (unpackLxHdBd && !Directory.Exists(outPath))
                    Directory.CreateDirectory(outPath);
            }
            
            Console.WriteLine($"outPath: '{outPath}'");

#if !DEBUG
            try
            {
#endif
                if (convertHit)
                    HitCLI.Test_HitToObj(inPath, outPath);
                else if (packLxmf)
                    LxmfCLI.PackLxmf(inPath, outPath, packMode);
                else if (unpackLxHdBd)
                    LxmfCLI.UnpackLxHdBd(hdPath, bdPath, outPath);
                else
                    LxmfCLI.UnpackLxmf(inPath, outPath);
                
                return false;
#if !DEBUG
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                return false;
            }
#endif

            return true;
        }

        static bool TryGetInPathAndOutPath(string[] args, int argCount, out string inPath, out string outPath)
        {
            inPath = null;
            outPath = null;
            for (int argIndex = 0; argIndex < argCount; argIndex++)
            {
                string arg = GetArg(argIndex, ref args);
                if (arg == "-i")
                    inPath = GetArg(argIndex + 1, ref args);
                else if (arg == "-o")
                    outPath = GetArg(argIndex + 1, ref args);
                /*else if (arg.StartsWith(_PACK_WITH_MODE))
                {
                    if (LxmfCLI.TryParseLxmfMode(arg.Substring(_PACK_WITH_MODE.Length), out LxmfMode mode))
                    {
                        packLxmf = true;
                        packMode = mode;
                    }
                }
                else if (arg == _EXPERIMENTAL_CONVERT_HIT)
                {
                    convertHit = true;
                }*/

                /*if ((inPath == null) && (outPath == null))
                    break;*/

                //Console.WriteLine(arg);
            }
            return 
                (inPath != null)
                &&
                (outPath != null)
            ;
        }

        static void EnsureOrInferOutPathDirectory(string inPath, string append, ref string outPath)
        {
            if (string.IsNullOrEmpty(outPath) || string.IsNullOrWhiteSpace(outPath))
                outPath = InferOutPath_Directory(inPath);
            else
            {
                outPath = Path.GetFullPath(outPath);
            
                if (File.Exists(outPath))
                    outPath = InferOutPath_Directory(inPath);
            }
            outPath += append;
            
            if (!Directory.Exists(outPath))
                Directory.CreateDirectory(outPath);
        }

        static string InferOutPath_Directory(string inPath)
        {
            string inPathParent = Path.GetFullPath(Path.Join(inPath, ".."));
            string outDirName = $"-{Path.GetFileName(inPath)}";
            return Path.Join(inPathParent, outDirName);
        }

        static string GetArg(int argIndex, string[] args)
            => TrimArg(args[argIndex]);
        static string GetArg(int argIndex, ref string[] args)
            => TrimArg(args[argIndex]);
        static string TrimArg(string arg)
            => arg.Trim('"', '\'');
    }
}