using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CosmoLib;

namespace Wyterraform.Scriptable
{
    public static partial class Help
    {
        const string _T = "    ";
        internal static string TabIn(uint distance = 1)
        {
            string ret = string.Empty;
            for (int i = 0; i < distance; i++)
            {
                ret += _T;
            }
            return ret;
        }
        
        static readonly IReadOnlyList<string> _CLI_HELP_ARG = new List<string>()
        {
            "--help",
            "-h",
            "/?"
        }.AsReadOnly();
        
        
        static readonly string _HELP_EXE_NAME_INIT = 
            //Path.GetFileName(Process.GetCurrentProcess().MainModule.FileName)
            //Path.GetFileName(System.Reflection.Assembly.GetExecutingAssembly().Location)
            Path.GetFileName(System.Reflection.Assembly.GetEntryAssembly().Location)
        ;
        static string _HELP_EXE_INFO = string.Empty;
        static Help()
        {
            
            /*if (Path.GetExtension(_HELP_EXE_NAME_INIT).Equals(".dll", StringComparison.OrdinalIgnoreCase))
            {
                _HELP_EXE_NAME_INIT = Path.ChangeExtension(_HELP_EXE_NAME_INIT, 
                    RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
                        ? ".exe"
                        : null
                    
                )
            }*/

            SetHelpExeInfo(null, "Executable description not specified...this should not happen");
        }
        public static void SetHelpExeInfo(string exeName, string exeInfo)
        {
            string finalExeName = (string.IsNullOrEmpty(exeName) || string.IsNullOrWhiteSpace(exeName))
                ? _HELP_EXE_NAME_INIT
                : exeName;
            
            _HELP_EXE_INFO = $"{Path.GetFileNameWithoutExtension(finalExeName)}:\n{TabIn()}{exeInfo}";
        }

        public static bool IsHelpArg(string arg)
            => _CLI_HELP_ARG.Any(x => x.Equals(arg, StringComparison.OrdinalIgnoreCase));
        public static bool WantsHelp()
            => Environment.GetCommandLineArgs().Any(x => IsHelpArg(x));
        
        public static void PrintHelp()
        {
            Console.WriteLine(_HELP_EXE_INFO);
            Console.WriteLine();
            Console.WriteLine("Help NYI");
        }
    }
}