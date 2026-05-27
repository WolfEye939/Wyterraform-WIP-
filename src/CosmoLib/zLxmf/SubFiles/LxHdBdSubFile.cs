using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CosmoLib.zLxmf
{
    public class LxHdBdSubFile : ILxmfSubFile
    {
        public byte[] Data
        {
            get
            {
                /*if (!_owner.TryGetTarget(out LxmfFile_HDBD owner))
                    throw new NullReferenceException($"{typeof(LxmfFile_HDBD).Name} {nameof(owner)} is null or something idk");*/
                
                List<byte> ret = new();
                for (uint i = _start; i < _end; i++)
                {
                    ret.Add(_owner.BdBytes[i]);
                }
                return ret.ToArray();
            }
        }

        public uint DataLength
        {
            get => _length;
        }

        public string EntryName
        {
            get;
            set;
        } = string.Empty;

        public string ContentOutputName
        {
            get => EntryName;
        }

        

        readonly LxmfFile_HDBD _owner;
        readonly uint _start;
        readonly uint _length;
        readonly uint _end;
        public LxHdBdSubFile(in LxmfFile_HDBD owner, string entryName, uint start, uint length)
        {
            _owner = owner;
            _start = start;
            _length = length;
            _end = start + length;

            EntryName = entryName;
        }
    }
}