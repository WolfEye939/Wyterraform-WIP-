using System;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Wyterraform.ViewModels;

namespace Wyterraform
{
    public interface IRxObject
    {
        T RASIC<T>(ref T backingField, T newValue, [CallerMemberName]string propertyName = null);
    }
}