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
    // Экран «Расходники»: CRUD по модели Consumable
    public partial class ConsumablesViewModel : ObservableObject
    {
        private readonly AppDbContext _db;

        [ObservableProperty] private ObservableCollection<Consumable> _consumables = new();
        [ObservableProperty] private Consumable? _selectedConsumable;

        [ObservableProperty] private ObservableCollection<Supplier> _suppliers = new();
        [ObservableProperty] private Supplier? _selectedSupplier;

        [ObservableProperty] private string _newNazvanie = string.Empty;
        [ObservableProperty] private string _newEdinicaIzmereniya = "шт";
        [ObservableProperty] private int _newOstatok;
        [ObservableProperty] private int _newMinOstatok;

        public ConsumablesViewModel() : this(new AppDbContext()) { }

        public ConsumablesViewModel(AppDbContext db)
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
                    ConsumableList = await _db.Consumables
                        .Include(c => c.Postavshhik)
                        .OrderBy(c => c.Nazvanie)
                        .ToListAsync(),
                    SupplierList = await _db.Suppliers.OrderBy(s => s.Nazvanie).ToListAsync()
                });

                Consumables = new ObservableCollection<Consumable>(data.ConsumableList);
                Suppliers = new ObservableCollection<Supplier>(data.SupplierList);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки расходников: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            if (string.IsNullOrWhiteSpace(NewNazvanie))
            {
                MessageBox.Show("Введите название расходника!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var consumable = new Consumable
            {
                Nazvanie = NewNazvanie,
                EdinicaIzmereniya = NewEdinicaIzmereniya,
                Oststok = NewOstatok,
                MinOstatok = NewMinOstatok,
                PostavshhikId = SelectedSupplier?.Id,
                Postavshhik = SelectedSupplier
            };

            try
            {
                await _db.RunSerializedAsync(async () =>
                {
                    _db.Consumables.Add(consumable);
                    await _db.SaveChangesAsync();
                });

                Consumables.Add(consumable);
                NewNazvanie = string.Empty;
                NewOstatok = 0;
                NewMinOstatok = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления расходника: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task UpdateAsync()
        {
            if (SelectedConsumable == null) return;

            try
            {
                await _db.RunSerializedAsync(() => _db.SaveChangesAsync());
                MessageBox.Show("Расходник обновлён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (SelectedConsumable == null) return;

            var result = MessageBox.Show($"Удалить расходник {SelectedConsumable.Nazvanie}?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                var item = SelectedConsumable;

                await _db.RunSerializedAsync(async () =>
                {
                    _db.Consumables.Remove(item);
                    await _db.SaveChangesAsync();
                });

                Consumables.Remove(item);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }
    }
}
