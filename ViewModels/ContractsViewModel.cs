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
    // Экран «Договоры»: CRUD по модели Contract + выбор поставщика
    public partial class ContractsViewModel : ObservableObject
    {
        private readonly AppDbContext _db;

        [ObservableProperty] private ObservableCollection<Contract> _contracts = new();
        [ObservableProperty] private Contract? _selectedContract;

        [ObservableProperty] private ObservableCollection<Supplier> _suppliers = new();
        [ObservableProperty] private Supplier? _selectedSupplier;

        [ObservableProperty] private string _newNomerDogovora = string.Empty;
        [ObservableProperty] private DateTime? _newDataDogovora = DateTime.Today;
        [ObservableProperty] private DateTime? _newSrokDeystviya;
        [ObservableProperty] private decimal _newSumma;

        // Пустой конструктор для дизайнера XAML
        public ContractsViewModel() : this(new AppDbContext()) { }

        public ContractsViewModel(AppDbContext db)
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
                    ContractList = await _db.Contracts
                        .Include(c => c.Postavshhik)
                        .OrderByDescending(c => c.DataDogovora)
                        .ToListAsync(),
                    SupplierList = await _db.Suppliers.OrderBy(s => s.Nazvanie).ToListAsync()
                });

                Contracts = new ObservableCollection<Contract>(data.ContractList);
                Suppliers = new ObservableCollection<Supplier>(data.SupplierList);

                if (SelectedSupplier == null) SelectedSupplier = Suppliers.FirstOrDefault();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки договоров: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            if (SelectedSupplier == null)
            {
                MessageBox.Show("Выберите поставщика!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(NewNomerDogovora))
            {
                MessageBox.Show("Введите номер договора!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var contract = new Contract
            {
                PostavshhikId = SelectedSupplier.Id,
                Postavshhik = SelectedSupplier,
                NomerDogovora = NewNomerDogovora,
                DataDogovora = NewDataDogovora ?? DateTime.Today,
                SrokDeystviya = NewSrokDeystviya,
                Summa = NewSumma
            };

            try
            {
                await _db.RunSerializedAsync(async () =>
                {
                    _db.Contracts.Add(contract);
                    await _db.SaveChangesAsync();
                });

                Contracts.Insert(0, contract);
                NewNomerDogovora = string.Empty;
                NewSumma = 0;
                NewSrokDeystviya = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления договора: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task UpdateAsync()
        {
            if (SelectedContract == null) return;

            try
            {
                // Сохраняем значения, изменённые прямо в таблице
                await _db.RunSerializedAsync(() => _db.SaveChangesAsync());
                MessageBox.Show("Договор обновлён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (SelectedContract == null) return;

            var result = MessageBox.Show($"Удалить договор {SelectedContract.NomerDogovora}?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                var item = SelectedContract;

                await _db.RunSerializedAsync(async () =>
                {
                    _db.Contracts.Remove(item);
                    await _db.SaveChangesAsync();
                });

                Contracts.Remove(item);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }
    }
}
