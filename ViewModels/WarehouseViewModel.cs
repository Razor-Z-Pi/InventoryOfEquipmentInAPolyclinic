using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InventoryOfEquipmentInAPolyclinic.Models;
using InventoryOfEquipmentInAPolyclinic.Services.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryOfEquipmentInAPolyclinic.ViewModels
{
    // Экран «Склад»: CRUD по модели WarehouseItem
    public partial class WarehouseViewModel : ObservableObject
    {
        private readonly AppDbContext _db;

        [ObservableProperty] private ObservableCollection<WarehouseItem> _warehouseItems = new();
        [ObservableProperty] private WarehouseItem? _selectedItem;

        [ObservableProperty] private ObservableCollection<Supplier> _suppliers = new();
        [ObservableProperty] private Supplier? _selectedSupplier;

        [ObservableProperty] private string _newNazvanie = string.Empty;
        [ObservableProperty] private string _newModel = string.Empty;
        [ObservableProperty] private int _newKolichestvo;
        [ObservableProperty] private decimal _newCena;

        public WarehouseViewModel() : this(new AppDbContext()) { }

        public WarehouseViewModel(AppDbContext db)
        {
            _db = db;
            // Данные загружаются при открытии экрана (OnLoaded в XAML)
        }

        [RelayCommand]
        private async Task LoadAsync()
        {
            try
            {
                // ИСПРАВЛЕНО: контекст общий с другими экранами, доступ сериализован
                var data = await _db.RunSerializedAsync(async () => new
                {
                    ItemList = await _db.WarehouseItems
                        .Include(w => w.Postavshhik)
                        .OrderBy(w => w.Nazvanie)
                        .ToListAsync(),
                    SupplierList = await _db.Suppliers.OrderBy(s => s.Nazvanie).ToListAsync()
                });

                WarehouseItems = new ObservableCollection<WarehouseItem>(data.ItemList);
                Suppliers = new ObservableCollection<Supplier>(data.SupplierList);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки склада: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            if (string.IsNullOrWhiteSpace(NewNazvanie))
            {
                MessageBox.Show("Введите название позиции!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var item = new WarehouseItem
            {
                Nazvanie = NewNazvanie,
                Model = NewModel,
                Kolichestvo = NewKolichestvo,
                Cena = NewCena,
                PostavshhikId = SelectedSupplier?.Id,
                Postavshhik = SelectedSupplier
            };

            try
            {
                await _db.RunSerializedAsync(async () =>
                {
                    _db.WarehouseItems.Add(item);
                    await _db.SaveChangesAsync();
                });

                WarehouseItems.Add(item);
                NewNazvanie = string.Empty;
                NewModel = string.Empty;
                NewKolichestvo = 0;
                NewCena = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления позиции: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task UpdateAsync()
        {
            if (SelectedItem == null) return;

            try
            {
                await _db.RunSerializedAsync(() => _db.SaveChangesAsync());
                MessageBox.Show("Позиция обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (SelectedItem == null) return;

            var result = MessageBox.Show($"Удалить позицию {SelectedItem.Nazvanie}?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                var item = SelectedItem;

                await _db.RunSerializedAsync(async () =>
                {
                    _db.WarehouseItems.Remove(item);
                    await _db.SaveChangesAsync();
                });

                WarehouseItems.Remove(item);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }
    }
}
