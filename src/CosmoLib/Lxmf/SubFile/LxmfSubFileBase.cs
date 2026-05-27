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
    public abstract class LxmfSubFileBase : ILxmfSubFile
    {
        string _fileName = null;
        public virtual string FileName
        {
            get => _fileName;
            internal set => _fileName = value;
        }

        byte[] _data = {};
        public virtual byte[] Data
        {
            get => _data;
            internal set => _data = value;
        }

        public virtual int DataLength
        {
            get => _data.Length;
        }
    }
}