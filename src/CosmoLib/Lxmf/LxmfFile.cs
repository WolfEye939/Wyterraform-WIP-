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
    public class LxmfFile
    {

        static readonly IReadOnlyList<byte> _COMMON_MAGIC = new List<byte>()
        {
            0x46,
            0x4D,
            0x58,
            0x4C
        }.AsReadOnly();
        static readonly ReadOnlyDictionary<Type, Func<ILxmfImpl>> _SUBTYPES = new(new Dictionary<Type, Func<ILxmfImpl>>()
        {
            {
                typeof(Lxmf_2_0_0_0),
                () => new Lxmf_2_0_0_0()
            }
        });
        static LxmfFile()
        {
            /*Type lxmfImpl = typeof(ILxmfImpl);
            
            var allTypes = lxmfImpl
                .Assembly
                .GetTypes()
            ;
            var subtypes = new Dictionary<Type, Func<ILxmfImpl>>();
            //var subtypeCtors = new List<Func<ILxmfImpl>>();
            foreach (Type type in allTypes)
            {
                if (type.IsInterface)
                    continue;
                if (!type.IsAssignableTo(lxmfImpl))
                    continue;
                
                var ctorInfo = type.GetConstructor(new Type[0]);
                if (ctorInfo == null)
                    throw new Exception("oh no");
                Func<ILxmfImpl> ctor = () => (ILxmfImpl)ctorInfo.Invoke(null);
                subtypes.Add(type, ctor);
            }
            _SUBTYPES = new(subtypes);*/
        }



        ObservableCollection<ILxmfSubFile> _subFiles = new();
        public ObservableCollection<ILxmfSubFile> SubFiles
        {
            get => _subFiles;
            protected set => _subFiles = value;
        }

        
        ILxmfImpl _impl = null;
        private LxmfFile()
        {
            
        }

        public static LxmfFile Create<TLxmfImpl>()
            where TLxmfImpl : ILxmfImpl
        {
            LxmfFile ret = new();
            ret._impl = _SUBTYPES[typeof(TLxmfImpl)]();
            return ret;
        }

        public static bool TryOpenFile(string path, out LxmfFile lxmf, bool throwIfFailed = false)
        {
            lxmf = new();
            if (lxmf.TryReadFile(path, throwIfFailed))
                return true;
            else if (throwIfFailed)
            
            lxmf = null;
            return false;
        }

        public bool TryReadFile(string path, bool throwIfFailed = false)
        {
            if (!File.Exists(path))
                return false;
            
            try
            {
                using (var stream = File.OpenRead(path))
                {
                    byte[] fileMagic = new byte[8];
                    if (stream.Read(fileMagic, 0, 8) < 8)
                        throw new Exception("Magic not long enough!");
                    
                    for (int i = 0; i < _COMMON_MAGIC.Count; i++)
                    {
                        if (_COMMON_MAGIC[i] != fileMagic[i])
                            throw new Exception($"Incorrect magic byte at {i}!");
                    }

                    foreach (var subtype in _SUBTYPES)
                    {
                        ILxmfImpl impl = subtype.Value();
                        if (!impl.MatchMagic(fileMagic, 4))
                            continue;
                        
                        try
                        {
                            impl.Read(this, stream);
                            _impl = impl;
                            break;
                        }
                        catch (Exception ex)
                        {
                            if (throwIfFailed)
                                throw ex;
                            else
                                Debug.WriteLine(ex);
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                if (throwIfFailed)
                    throw ex;
                else
                    Debug.WriteLine(ex);
                return false;
            }
        }

        public ILxmfSubFile AddSubFile(string path, byte[] data)
        {
            var subFile = _impl.CreateFile(path, data);
            SubFiles.Add(subFile);
            return subFile;
        }

        /*public bool TryWriteFile<TLxmfImpl>(string path)
            where TLxmfImpl : ILxmfImpl
        {
            Type targetImplType = typeof(TLxmfImpl);
            
            if
            (
                (_impl != null)
                &&
                (_impl.GetType() == targetImplType)
            )
            {
                //_impl is already set appropriately, so don't mess with it
            }
            else
            {
                _impl = _SUBTYPES[targetImplType]();
            }
            return TryWriteFile(path);
        }*/


        public bool TryWriteFile(string path)
        {
            try
            {
                using (var stream = File.Create(path))
                {
                    stream.Position = 0;
                    stream.SetLength(0);

                    stream.Write(_COMMON_MAGIC.ToArray(), 0, _COMMON_MAGIC.Count);
                    _impl.Write(this, stream);
                }
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                return false;
            }
        }

        public static event EventHandler<DEBUG_SubFileEventArgs> DEBUG_SubFileEvent;

        internal static void DEBUG_RaiseSubFileEvent(object sender, DEBUG_SubFileEventArgs e)
        {
#if DEBUG
            DEBUG_SubFileEvent?.Invoke(sender, e);
#endif
        }
    }
}