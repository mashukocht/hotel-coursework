using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.BLL.Services;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Hotel.Interfaces.Services;

namespace Hotel.PL.ViewModels;

public partial class GuestEditViewModel : ObservableObject
{
    private readonly IGuestService _guestService;
    private readonly GuestDto? _editingGuest;

    [ObservableProperty] private string _fullName = "";
    [ObservableProperty] private string _phone = "";
    [ObservableProperty] private string _email = "";
    [ObservableProperty] private DateTimeOffset? _birthDate;
    [ObservableProperty] private string _errorMessage = "";
    [ObservableProperty] private string _windowTitle = "Новый гость";

    public event Action? OnGuestCreated;

    public GuestEditViewModel(IGuestService guestService, GuestDto? editingGuest = null)
    {
        _guestService = guestService;
        _editingGuest = editingGuest;

        if (_editingGuest != null)
        {
            WindowTitle = "Редактирование гостя";
            FullName = _editingGuest.FullName;
            Phone = _editingGuest.Phone ?? "";
            Email = _editingGuest.Email ?? "";
            BirthDate = _editingGuest.BirthDate;
        }
    }

    partial void OnPhoneChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return;
        var digits = new string(value.Where(char.IsDigit).ToArray());
        if (digits.Length >= 11 && digits.StartsWith("7"))
        {
            Phone = $"+7 ({digits.Substring(1, 3)}) {digits.Substring(4, 3)}-{digits.Substring(7, 2)}-{digits.Substring(9, 2)}";
        }
    }

    [RelayCommand]
    private async Task SaveGuestAsync()
    {
        ErrorMessage = "";

        if (string.IsNullOrWhiteSpace(FullName))
        {
            ErrorMessage = "ФИО обязательно для заполнения.";
            return;
        }
        if (string.IsNullOrWhiteSpace(Phone))
        {
            ErrorMessage = "Телефон обязателен для заполнения.";
            return;
        }
        if (string.IsNullOrWhiteSpace(Email))
        {
            ErrorMessage = "Email обязателен для заполнения.";
            return;
        }

        var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        if (!Regex.IsMatch(Email, emailPattern))
        {
            ErrorMessage = "Некорректный формат Email. Пример: name@mail.ru";
            return;
        }

        var phoneDigits = new string(Phone.Where(char.IsDigit).ToArray());
        if (phoneDigits.Length != 11)
        {
            ErrorMessage = "Телефон должен содержать 11 цифр (например, 79891243180).";
            return;
        }

        if (_editingGuest == null)
        {
            var guestDto = new GuestDto
            {
                FullName = FullName,
                Phone = Phone,
                Email = Email,
                BirthDate = BirthDate?.DateTime.Date
            };
            await _guestService.CreateGuestAsync(guestDto);
        }
        else
        {
            var guestDto = new GuestDto
            {
                GuestId = _editingGuest.GuestId,
                FullName = FullName,
                Phone = Phone,
                Email = Email,
                BirthDate = BirthDate?.DateTime.Date
            };
            await _guestService.UpdateGuestAsync(guestDto);
        }

        OnGuestCreated?.Invoke();
    }

    [RelayCommand]
    private void Close()
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            foreach (var window in desktop.Windows)
            {
                if (window.DataContext == this)
                {
                    window.Close();
                    break;
                }
            }
        }
    }
}