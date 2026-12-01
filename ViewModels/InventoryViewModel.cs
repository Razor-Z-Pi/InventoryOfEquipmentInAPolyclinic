using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InventoryOfEquipmentInAPolyclinic.Models;
using InventoryOfEquipmentInAPolyclinic.Services.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryOfEquipmentInAPolyclinic.ViewModels
{
    // Экран «Инвентаризация»: CRUD по Inventory и его позициям InventoryStatement
    public partial class InventoryViewModel : ObservableObject
    {
        private readonly AppDbContext _db;

        [ObservableProperty] private ObservableCollection<Inventory> _inventories = new();
        [ObservableProperty] private Inventory? _selectedInventory;

        [ObservableProperty] private ObservableCollection<InventoryStatement> _statements = new();
        [ObservableProperty] private InventoryStatement? _selectedStatement;

        [ObservableProperty] private ObservableCollection<Equipment> _equipments = new();
        [ObservableProperty] private Equipment? _selectedEquipment;

        [ObservableProperty] private string _newNomer = string.Empty;
        [ObservableProperty] private DateTime? _newDataNachala = DateTime.Today;
        [ObservableProperty] private DateTime? _newDataOkonchaniya;

        [ObservableProperty] private bool _newNalichie = true;
        [ObservableProperty] private string _newPrimechanie = string.Empty;

        public InventoryViewModel() : this(new AppDbContext()) { }

        public InventoryViewModel(AppDbContext db)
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
                    InventoryList = await _db.Inventories
                        .OrderByDescending(i => i.DataNachala)
                        .ToListAsync(),
                    EquipmentList = await _db.Equipments.OrderBy(e => e.Nazvanie).ToListAsync()
                });

                var previousId = SelectedInventory?.Id;

                Inventories = new ObservableCollection<Inventory>(data.InventoryList);
                Equipments = new ObservableCollection<Equipment>(data.EquipmentList);

                // Восстанавливаем выбор, чтобы не сбрасывать правую панель
                SelectedInventory = previousId == null
                    ? Inventories.FirstOrDefault()
                    : Inventories.FirstOrDefault(i => i.Id == previousId) ?? Inventories.FirstOrDefault();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки инвентаризаций: {ex.Message}");
            }
        }

        // Позиции подгружаются при выборе инвентаризации
        partial void OnSelectedInventoryChanged(Inventory? value)
        {
            _ = LoadStatementsAsync(value);
        }

        private async Task LoadStatementsAsync(Inventory? inventory)
        {
            if (inventory == null)
            {
                Statements = new ObservableCollection<InventoryStatement>();
                return;
            }

            try
            {
                var inventoryId = inventory.Id;

                var list = await _db.RunSerializedAsync(() =>
                    _db.InventoryStatements
                        .Include(s => s.Oborudovanie)
                        .Where(s => s.InventarizaciyaId == inventoryId)
                        .ToListAsync());

                // Пока шёл запрос, пользователь мог выбрать другую инвентаризацию
                if (SelectedInventory?.Id == inventoryId)
                    Statements = new ObservableCollection<InventoryStatement>(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки позиций: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            if (string.IsNullOrWhiteSpace(NewNomer))
            {
                MessageBox.Show("Введите номер инвентаризации!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var inventory = new Inventory
            {
                Nomer = NewNomer,
                DataNachala = NewDataNachala ?? DateTime.Today,
                DataOkonchaniya = NewDataOkonchaniya
            };

            try
            {
                await _db.RunSerializedAsync(async () =>
                {
                    _db.Inventories.Add(inventory);
                    await _db.SaveChangesAsync();
                });

                Inventories.Insert(0, inventory);
                SelectedInventory = inventory;
                NewNomer = string.Empty;
                NewDataOkonchaniya = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления инвентаризации: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task UpdateAsync()
        {
            if (SelectedInventory == null && SelectedStatement == null) return;

            try
            {
                await _db.RunSerializedAsync(() => _db.SaveChangesAsync());
                MessageBox.Show("Изменения сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (SelectedInventory == null) return;

            var result = MessageBox.Show($"Удалить инвентаризацию {SelectedInventory.Nomer} вместе с позициями?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                var item = SelectedInventory;

                await _db.RunSerializedAsync(async () =>
                {
                    _db.Inventories.Remove(item);
                    await _db.SaveChangesAsync();
                });

                Inventories.Remove(item);
                Statements = new ObservableCollection<InventoryStatement>();
                SelectedInventory = Inventories.FirstOrDefault();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task AddStatementAsync()
        {
            if (SelectedInventory == null)
            {
                MessageBox.Show("Сначала выберите инвентаризацию!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedEquipment == null)
            {
                MessageBox.Show("Выберите оборудование!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Statements.Any(s => s.OborudovanieId == SelectedEquipment.Id))
            {
                MessageBox.Show("Это оборудование уже добавлено в инвентаризацию.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var statement = new InventoryStatement
            {
                InventarizaciyaId = SelectedInventory.Id,
                Inventarizaciya = SelectedInventory,
                OborudovanieId = SelectedEquipment.Id,
                Oborudovanie = SelectedEquipment,
                Nalichie = NewNalichie,
                Primechanie = NewPrimechanie
            };

            try
            {
                await _db.RunSerializedAsync(async () =>
                {
                    _db.InventoryStatements.Add(statement);
                    await _db.SaveChangesAsync();
                });

                Statements.Add(statement);
                NewPrimechanie = string.Empty;
                NewNalichie = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления позиции: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task DeleteStatementAsync()
        {
            if (SelectedStatement == null) return;

            try
            {
                var item = SelectedStatement;

                await _db.RunSerializedAsync(async () =>
                {
                    _db.InventoryStatements.Remove(item);
                    await _db.SaveChangesAsync();
                });

                Statements.Remove(item);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления позиции: {ex.Message}");
            }
        }
    }
}
