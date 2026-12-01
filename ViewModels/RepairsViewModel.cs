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
    // Экран «Ремонты»: CRUD по модели Repair
    public partial class RepairsViewModel : ObservableObject
    {
        private readonly AppDbContext _db;

        [ObservableProperty] private ObservableCollection<Repair> _repairs = new();
        [ObservableProperty] private Repair? _selectedRepair;

        [ObservableProperty] private ObservableCollection<Equipment> _equipments = new();
        [ObservableProperty] private Equipment? _selectedEquipment;

        [ObservableProperty] private ObservableCollection<Employee> _employees = new();
        [ObservableProperty] private Employee? _selectedEmployee;

        [ObservableProperty] private DateTime? _newDataNachala = DateTime.Today;
        [ObservableProperty] private DateTime? _newDataOkonchaniya;
        [ObservableProperty] private string _newOpisanie = string.Empty;
        [ObservableProperty] private decimal _newStoimost;

        public RepairsViewModel() : this(new AppDbContext()) { }

        public RepairsViewModel(AppDbContext db)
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
                    RepairList = await _db.Repairs
                        .Include(r => r.Oborudovanie)
                        .Include(r => r.Ispolnitel)
                        .OrderByDescending(r => r.DataNachala)
                        .ToListAsync(),
                    EquipmentList = await _db.Equipments.OrderBy(e => e.Nazvanie).ToListAsync(),
                    EmployeeList = await _db.Employees.OrderBy(e => e.FullName).ToListAsync()
                });

                Repairs = new ObservableCollection<Repair>(data.RepairList);
                Equipments = new ObservableCollection<Equipment>(data.EquipmentList);
                Employees = new ObservableCollection<Employee>(data.EmployeeList);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки ремонтов: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            if (SelectedEquipment == null)
            {
                MessageBox.Show("Выберите оборудование!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var repair = new Repair
            {
                OborudovanieId = SelectedEquipment.Id,
                Oborudovanie = SelectedEquipment,
                DataNachala = NewDataNachala ?? DateTime.Today,
                DataOkonchaniya = NewDataOkonchaniya,
                Opisanie = NewOpisanie,
                Stoimost = NewStoimost,
                IspolnitelId = SelectedEmployee?.Id,
                Ispolnitel = SelectedEmployee
            };

            try
            {
                await _db.RunSerializedAsync(async () =>
                {
                    _db.Repairs.Add(repair);
                    await _db.SaveChangesAsync();
                });

                Repairs.Insert(0, repair);
                NewOpisanie = string.Empty;
                NewStoimost = 0;
                NewDataOkonchaniya = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления ремонта: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task UpdateAsync()
        {
            if (SelectedRepair == null) return;

            try
            {
                await _db.RunSerializedAsync(() => _db.SaveChangesAsync());
                MessageBox.Show("Запись о ремонте обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (SelectedRepair == null) return;

            var result = MessageBox.Show("Удалить запись о ремонте?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                var item = SelectedRepair;

                await _db.RunSerializedAsync(async () =>
                {
                    _db.Repairs.Remove(item);
                    await _db.SaveChangesAsync();
                });

                Repairs.Remove(item);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }
    }
}
