using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InventoryOfEquipmentInAPolyclinic.Models;
using InventoryOfEquipmentInAPolyclinic.Services;
using InventoryOfEquipmentInAPolyclinic.Services.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryOfEquipmentInAPolyclinic.ViewModels
{
    public partial class SuppliersViewModel : ObservableObject
    {
        private readonly AppDbContext _db;

        [ObservableProperty]
        private ObservableCollection<Supplier> _suppliers = new();

        [ObservableProperty]
        private Supplier? _selectedSupplier;

        [ObservableProperty] private string _newNazvanie = string.Empty;
        [ObservableProperty] private string _newInn = string.Empty;
        [ObservableProperty] private string _newTelefon = string.Empty;

        // Пустой конструктор для дизайнера XAML
        public SuppliersViewModel() : this(new AppDbContext()) { }

        public SuppliersViewModel(AppDbContext db)
        {
            _db = db;
            _ = LoadAsync();
        }

        [RelayCommand]
        private async Task LoadAsync()
        {
            try
            {
                // ИСПРАВЛЕНО: _db общий с MainViewModel, поэтому запрос ставится в очередь.
                // Раньше LoadAsync() стартовал одновременно с MainViewModel.LoadDataAsync()
                // и EF Core бросал InvalidOperationException о второй операции на контексте.
                var list = await _db.RunSerializedAsync(() => _db.Suppliers.AsNoTracking().ToListAsync());
                Suppliers = new ObservableCollection<Supplier>(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            if (string.IsNullOrWhiteSpace(NewNazvanie)) return;

            try
            {
                var s = new Supplier
                {
                    Nazvanie = NewNazvanie,
                    Inn = NewInn,
                    Telefon = NewTelefon
                };

                // ИСПРАВЛЕНО: операция ставится в очередь общего контекста
                await _db.RunSerializedAsync(async () =>
                {
                    _db.Suppliers.Add(s);
                    await _db.SaveChangesAsync();
                });

                Suppliers.Add(s);
                NewNazvanie = NewInn = NewTelefon = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task UpdateAsync()
        {
            if (SelectedSupplier == null) return;

            try
            {
                // ИСПРАВЛЕНО: операция ставится в очередь общего контекста
                await _db.RunSerializedAsync(() => _db.SaveChangesAsync());
                MessageBox.Show("Данные поставщика обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (SelectedSupplier == null) return;

            var result = MessageBox.Show($"Удалить поставщика {SelectedSupplier.Nazvanie}?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // ИСПРАВЛЕНО: операция ставится в очередь общего контекста
                    await _db.RunSerializedAsync(async () =>
                    {
                        _db.Suppliers.Remove(SelectedSupplier);
                        await _db.SaveChangesAsync();
                    });

                    Suppliers.Remove(SelectedSupplier);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления (возможно, есть связанные договоры): {ex.Message}");
                }
            }
        }
    }
}