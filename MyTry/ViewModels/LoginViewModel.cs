using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using MyTry.Models;
using System.Linq;

namespace MyTry.ViewModels
{
    public partial class LoginViewModel : ViewModelBase
    {
        private readonly ShohrinContext _context;

        public LoginViewModel() : this(new ShohrinContext()) { }

        public LoginViewModel(ShohrinContext context)
        {
            _context = context;
        }

        [ObservableProperty] private string? loginPage;
        [ObservableProperty] private string? password;
        [ObservableProperty] private string? message;

        // ===== Обычный вход =====

        [RelayCommand]
        private void Enter()
        {
            var user = _context.Users
                .Include(x => x.Role)
                .FirstOrDefault(x => x.Login == LoginPage &&
                                     x.Password == Password);

            if (user != null)
            {
                MainWindowViewModel.Instance!.LoginUser = user;
                MainWindowViewModel.Instance!.PageSwitcher =
                    new ProductListViewModel(_context, user);
            }
            else
            {
                Message = "Неверный логин или пароль";
            }
        }

        // ===== Вход как гость =====

        [RelayCommand]
        private void EnterAsGuest()
        {
            var guest = new User
            {
                Name = "Гость",
                Login = "guest",
                Role = new Role { Name = "Гость" }
            };

            MainWindowViewModel.Instance!.LoginUser = guest;
            MainWindowViewModel.Instance!.PageSwitcher =
                new ProductListViewModel(_context, guest);
        }
    }
}