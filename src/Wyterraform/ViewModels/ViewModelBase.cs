using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ReactiveUI;

namespace Wyterraform.ViewModels
{
    public abstract class ViewModelBase : RxObjectBase, IViewLocatable
    {
        Type _viewType = null;
        public Type ViewType
        {
            get
            {
                if (_viewType == null)
                {
                    var thisType = this.GetType();
                    _viewType = thisType.Assembly.GetType(thisType.FullName.Replace("ViewModel", "View"));
                    /*if (_viewType == null)
                        throw new Exception($"{thisType.FullName} ViewType not found!");*/
                }
                return _viewType;
            }
        }
    }
}
