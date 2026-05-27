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
    internal static partial class Args
    {
        public const string CLI_ACTION_ARG = "--cli";
        public const string UNPACK_LXMF = "unpack";
        public const string PACK_LXMF = "pack";
        public const string EXPERIMENTAL = "TEST_";
        public const string CONVERT_HIT = "hit2obj";
    }
}