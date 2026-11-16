using Avalonia.Controls;
using Hotel.PL.ViewModels;

namespace Hotel.PL.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        DataContext = new LoginViewModel();
        
        // Когда пользователь нажал "Войти" — открываем главное окно
        var vm = (LoginViewModel)DataContext;
        vm.OnLoginSuccess += () =>
        {
            var mainWindow = new MainWindow(Program.GetHotelContext());
            mainWindow.Show();
            this.Close();
        };
    }
}