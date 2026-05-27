using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CosmoLib.zLxmf
{
    public interface ILxmfSubFile
    {
        byte[] Data
        {
            get;
        }

        uint DataLength
        {
            get;
        }

        string EntryName
        {
            get;
        }

        string ContentOutputName
        {
            get;
        }
    }
}