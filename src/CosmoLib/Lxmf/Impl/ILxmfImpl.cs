using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CosmoLib.Lxmf
{
    public interface ILxmfImpl
    {
        bool MatchMagic(byte[] subtypeMagic, int startIndex);
        
        void Read(in LxmfFile file, in Stream stream);

        void Write(in LxmfFile file, in Stream stream);

        ILxmfSubFile CreateFile(string path, byte[] data);
    }
}