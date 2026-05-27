using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace CosmoLib.Lxmf
{
    public class LxmfSubFile : LxmfSubFileBase
    {
        public LxmfSubFile(string fileName, byte[] data)
            : base()
        {
            FileName = fileName;
            Data = data;
        }
    }
}