using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyTry.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace MyTry.ViewModels
{
    public partial class ProductEditViewModel : ViewModelBase
    {
        private readonly ShohrinContext _context;
        private readonly Product? _editingProduct;

        public bool IsEditMode { get; }

        // ===== Поля продукта =====

        [ObservableProperty] private string? discription;
        [ObservableProperty] private int? price;
        [ObservableProperty] private int? discount;
        [ObservableProperty] private int? countOnStorage;
        [ObservableProperty] private string? unitOfMeasurement;

        // ===== Справочники =====

        public ObservableCollection<Category> Categories { get; }
        public ObservableCollection<Creator> Creators { get; }
        public ObservableCollection<Seller> Sellers { get; }
        public ObservableCollection<BootType> BootTypes { get; }

        [ObservableProperty] private Category? selectedCategory;
        [ObservableProperty] private Creator? selectedCreator;
        [ObservableProperty] private Seller? selectedSeller;
        [ObservableProperty] private BootType? selectedBootType;

        // ===== Добавление =====

        public ProductEditViewModel(ShohrinContext context)
        {
            _context = context;
            IsEditMode = false;

            Categories = new ObservableCollection<Category>(_context.Categories);
            Creators = new ObservableCollection<Creator>(_context.Creators);
            Sellers = new ObservableCollection<Seller>(_context.Sellers);
            BootTypes = new ObservableCollection<BootType>(_context.BootTypes);
        }

        // ===== Редактирование =====

        public ProductEditViewModel(ShohrinContext context, Product product)
            : this(context)
        {
            _editingProduct = product;
            IsEditMode = true;

            Discription = product.Discription;
            Price = product.Price;
            Discount = product.Discount;
            CountOnStorage = product.CountOnStorage;
            UnitOfMeasurement = product.UnitOfMeasurement;

            SelectedCategory = Categories.FirstOrDefault(x => x.CategoryId == product.CategoryId);
            SelectedCreator = Creators.FirstOrDefault(x => x.CreatorId == product.CreatorId);
            SelectedSeller = Sellers.FirstOrDefault(x => x.SellerId == product.SellerId);
            SelectedBootType = BootTypes.FirstOrDefault(x => x.BootTypeId == product.BootTypeId);
        }

        // ===== Сохранение =====

        [RelayCommand]
        private void Save()
        {
            if (SelectedCategory == null ||
                SelectedCreator == null ||
                SelectedSeller == null ||
                SelectedBootType == null)
                return;

            if (IsEditMode && _editingProduct != null)
            {
                _editingProduct.Discription = Discription;
                _editingProduct.Price = Price ?? 0;
                _editingProduct.Discount = Discount ?? 0;
                _editingProduct.CountOnStorage = CountOnStorage ?? 0;
                _editingProduct.UnitOfMeasurement = UnitOfMeasurement;

                _editingProduct.CategoryId = SelectedCategory.CategoryId;
                _editingProduct.CreatorId = SelectedCreator.CreatorId;
                _editingProduct.SellerId = SelectedSeller.SellerId;
                _editingProduct.BootTypeId = SelectedBootType.BootTypeId;
            }
            else
            {
                _context.Products.Add(new Product
                {
                    Discription = Discription,
                    Price = Price ?? 0,
                    Discount = Discount ?? 0,
                    CountOnStorage = CountOnStorage ?? 0,
                    UnitOfMeasurement = UnitOfMeasurement,
                    CategoryId = SelectedCategory.CategoryId,
                    CreatorId = SelectedCreator.CreatorId,
                    SellerId = SelectedSeller.SellerId,
                    BootTypeId = SelectedBootType.BootTypeId
                });
            }

            _context.SaveChanges();

            MainWindowViewModel.Instance!.PageSwitcher =
                new ProductListViewModel(_context,
                    MainWindowViewModel.Instance!.LoginUser!);
        }

        [RelayCommand]
        private void Cancel()
        {
            MainWindowViewModel.Instance!.PageSwitcher =
                new ProductListViewModel(_context,
                    MainWindowViewModel.Instance!.LoginUser!);
        }
    }
}