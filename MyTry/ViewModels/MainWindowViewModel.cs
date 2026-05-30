using CommunityToolkit.Mvvm.ComponentModel;
using MyTry.Models;

namespace MyTry.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private readonly ShohrinContext _context;

        [ObservableProperty] ViewModelBase? pageSwitcher;
        public static MainWindowViewModel Instance { get;set; }

        [ObservableProperty] User? loginUser;

        public MainWindowViewModel(): this(new ShohrinContext()) { }

        public MainWindowViewModel(ShohrinContext context)
        {
            _context = context;
            Instance = this;
            pageSwitcher = new LoginViewModel(_context);
        }
    }
}
