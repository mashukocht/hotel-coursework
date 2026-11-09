using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Hotel.PL.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    // Текущий текст, который будет показываться справа
    [ObservableProperty]
    private string _currentPageText = "Добро пожаловать! Выберите вкладку слева.";

    // Команды для кнопок
    [RelayCommand]
    private void ShowBookings() => CurrentPageText = "Здесь будет список БРОНЕЙ";

    [RelayCommand]
    private void ShowGuests() => CurrentPageText = "Здесь будет список ГОСТЕЙ";

    [RelayCommand]
    private void ShowRooms() => CurrentPageText = "Здесь будет список НОМЕРОВ";

    [RelayCommand]
    private void ShowCleaning() => CurrentPageText = "Здесь будет список УБОРКИ";
}