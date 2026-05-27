using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CosmoLib.zLxmf
{
    public interface ILxmfFile
    {
        ObservableCollection<ILxmfSubFile> SubFiles
        {
            get;
        }

        void LoadFromBytes(byte[] bytes);
        void LoadFromPairBytes(byte[] hdBytes, byte[] bdBytes);
        void LoadFromContentDump(string path);

        byte[] ToBytes();
    }
}