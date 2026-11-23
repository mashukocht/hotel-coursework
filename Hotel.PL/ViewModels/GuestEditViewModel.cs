using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.DAL.Data;
using Hotel.DomainModel.Entities;
using Hotel.Interfaces.DTO;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Hotel.PL.ViewModels;

public partial class GuestEditViewModel : ObservableObject
{
    private readonly HotelContext _context;
    private readonly GuestDto? _editingGuest;

    [ObservableProperty] private string _fullName = "";
    [ObservableProperty] private string _phone = "";
    [ObservableProperty] private string _email = "";
    [ObservableProperty] private DateTimeOffset? _birthDate;
    [ObservableProperty] private string _errorMessage = "";
    [ObservableProperty] private string _windowTitle = "Новый гость";

    public event Action? OnGuestCreated;

    public GuestEditViewModel(HotelContext context, GuestDto? editingGuest = null)
    {
        _context = context;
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

        // Проверка обязательных полей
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

        // Проверка Email
        var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        if (!Regex.IsMatch(Email, emailPattern))
        {
            ErrorMessage = "Некорректный формат Email. Пример: name@mail.ru";
            return;
        }

        // Проверка телефона
        var phoneDigits = new string(Phone.Where(char.IsDigit).ToArray());
        if (phoneDigits.Length != 11)
        {
            ErrorMessage = "Телефон должен содержать 11 цифр (например, 79208159122).";
            return;
        }

        if (_editingGuest == null)
        {
            // Создаем нового
            var guest = new Guest
            {
                FullName = FullName,
                Phone = Phone,
                Email = Email,
                BirthDate = BirthDate?.DateTime.Date
            };
            _context.Guests.Add(guest);
        }
        else
        {
            // Редактируем существующего
            var guest = await _context.Guests.FindAsync(_editingGuest.GuestId);
            if (guest != null)
            {
                guest.FullName = FullName;
                guest.Phone = Phone;
                guest.Email = Email;
                guest.BirthDate = BirthDate?.DateTime.Date;
            }
        }

        await _context.SaveChangesAsync();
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