using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using MyTry.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace MyTry.ViewModels
{
    public partial class ProductListViewModel : ViewModelBase
    {
        private readonly ShohrinContext _context;

        [ObservableProperty] private User? currentUser;
        [ObservableProperty] private Product? selectedProduct;

        [ObservableProperty] private string? searchText = string.Empty;
        [ObservableProperty] private string? selectedSortOption = "Название";
        [ObservableProperty] private ObservableCollection<string> sortOptions = new();
        [ObservableProperty] private ObservableCollection<Product> products = new();

        // ===== Роль =====

        private string RoleName => CurrentUser?.Role?.Name ?? "";

        // ===== Разрешения =====

        public bool CanEdit => RoleName == "Администратор";

        public bool CanManage =>
            RoleName == "Администратор" ||
            RoleName == "Менеджер";

        // ===== Конструктор =====

        public ProductListViewModel(ShohrinContext context, User currentUser)
        {
            _context = context;
            CurrentUser = currentUser;

            SortOptions = new ObservableCollection<string>
            {
                "Название",
                "Цена",
                "Скидка",
                "Категория",
                "Количество ↑",
                "Количество ↓"
            };

            Load();
        }

        // ===== Загрузка =====

        [RelayCommand]
        public void Load()
        {
            var query = _context.Products
                .Include(x => x.Category)
                .Include(x => x.Creator)
                .Include(x => x.Seller)
                .AsQueryable();

            // 🔎 Поиск (только Админ + Менеджер)
            if (CanManage && !string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(x =>
                    x.Discription!.Contains(SearchText) ||
                    x.Price.ToString().Contains(SearchText) ||
                    x.Discount.ToString().Contains(SearchText) ||
                    x.Category!.Name.Contains(SearchText));
            }

            // 📊 Сортировка (только Админ + Менеджер)
            if (CanManage)
            {
                query = SelectedSortOption switch
                {
                    "Название" => query.OrderBy(x => x.Discription),
                    "Цена" => query.OrderBy(x => x.Price),
                    "Скидка" => query.OrderBy(x => x.Discount),
                    "Категория" => query.OrderBy(x => x.Category!.Name),
                    "Количество ↑" => query.OrderBy(x => x.CountOnStorage),
                    "Количество ↓" => query.OrderByDescending(x => x.CountOnStorage),
                    _ => query.OrderBy(x => x.Discription)
                };
            }

            var list = query.ToList();

            Products.Clear();
            foreach (var item in list)
                Products.Add(item);
        }

        // Автообновление

        partial void OnSearchTextChanged(string? value)
        {
            if (CanManage)
                Load();
        }

        partial void OnSelectedSortOptionChanged(string? value)
        {
            if (CanManage)
                Load();
        }

        // ===== Сброс =====

        [RelayCommand]
        private void ResetFilter()
        {
            if (!CanManage)
                return;

            SearchText = string.Empty;
            SelectedSortOption = "Название";
            Load();
        }

        // ===== CRUD (только Админ) =====

        [RelayCommand]
        private void AddProduct()
        {
            if (!CanEdit) return;

            MainWindowViewModel.Instance!.PageSwitcher =
                new ProductEditViewModel(_context);
        }

        [RelayCommand]
        private void EditProduct()
        {
            if (!CanEdit || SelectedProduct == null) return;

            MainWindowViewModel.Instance!.PageSwitcher =
                new ProductEditViewModel(_context, SelectedProduct);
        }

        [RelayCommand]
        private void DeleteProduct()
        {
            if (!CanEdit || SelectedProduct == null) return;

            _context.Products.Remove(SelectedProduct);
            _context.SaveChanges();
            Load();
        }
    }
}