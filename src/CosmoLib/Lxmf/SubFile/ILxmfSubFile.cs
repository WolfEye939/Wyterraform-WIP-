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
    public interface ILxmfSubFile
    {
        string FileName
        {
            get;
        }

        int DataLength
        {
            get;
        }
        
        byte[] Data
        {
            get;
        }
    }
}