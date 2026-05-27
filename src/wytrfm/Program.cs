using System;
using System.Linq;
using Wyterraform.Scriptable;

namespace wytrfm
{
    public static partial class Program
    {
        static void Main(string[] args)
        {
            Help.SetHelpExeInfo(null, "Command-line entry point for Wyterraform. Preferred for operation from terminal or scripting purposes.");

            CommandLine.EntryPoint(
                args
                , false
                , true
                , out _
            );
        }
    }
}