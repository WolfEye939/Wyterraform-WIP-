using System;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Wyterraform.ViewModels;
using ReactiveUI;

namespace Wyterraform
{
    public class RxObjectBase : ReactiveObject, IRxObject
    {
        public virtual T RASIC<T>(ref T backingField, T newValue, [CallerMemberName] string propertyName = null)
            => this.RaiseAndSetIfChanged(ref backingField, newValue, propertyName);
    }
}