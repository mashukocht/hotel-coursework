using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;

namespace Hotel.PL.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    public event Action? OnLoginSuccess;

    [RelayCommand]
    private void Login()
    {
        OnLoginSuccess?.Invoke();
    }
}