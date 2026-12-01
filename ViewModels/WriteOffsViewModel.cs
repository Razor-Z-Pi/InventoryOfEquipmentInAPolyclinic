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
    // Экран «Списание»: CRUD по модели WriteOff
    public partial class WriteOffsViewModel : ObservableObject
    {
        private readonly AppDbContext _db;

        [ObservableProperty] private ObservableCollection<WriteOff> _writeOffs = new();
        [ObservableProperty] private WriteOff? _selectedWriteOff;

        [ObservableProperty] private ObservableCollection<Equipment> _equipments = new();
        [ObservableProperty] private Equipment? _selectedEquipment;

        [ObservableProperty] private DateTime? _newDataSpisaniya = DateTime.Today;
        [ObservableProperty] private string _newPrichina = string.Empty;
        [ObservableProperty] private string _newDokument = string.Empty;

        public WriteOffsViewModel() : this(new AppDbContext()) { }

        public WriteOffsViewModel(AppDbContext db)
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
                    WriteOffList = await _db.WriteOffs
                        .Include(w => w.Oborudovanie)
                        .OrderByDescending(w => w.DataSpisaniya)
                        .ToListAsync(),
                    EquipmentList = await _db.Equipments.OrderBy(e => e.Nazvanie).ToListAsync()
                });

                WriteOffs = new ObservableCollection<WriteOff>(data.WriteOffList);
                Equipments = new ObservableCollection<Equipment>(data.EquipmentList);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки списаний: {ex.Message}");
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

            var writeOff = new WriteOff
            {
                OborudovanieId = SelectedEquipment.Id,
                Oborudovanie = SelectedEquipment,
                DataSpisaniya = NewDataSpisaniya ?? DateTime.Today,
                Prichina = NewPrichina,
                Dokument = NewDokument
            };

            try
            {
                await _db.RunSerializedAsync(async () =>
                {
                    _db.WriteOffs.Add(writeOff);
                    await _db.SaveChangesAsync();
                });

                WriteOffs.Insert(0, writeOff);
                NewPrichina = string.Empty;
                NewDokument = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления списания: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task UpdateAsync()
        {
            if (SelectedWriteOff == null) return;

            try
            {
                await _db.RunSerializedAsync(() => _db.SaveChangesAsync());
                MessageBox.Show("Запись о списании обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (SelectedWriteOff == null) return;

            var result = MessageBox.Show("Удалить запись о списании?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                var item = SelectedWriteOff;

                await _db.RunSerializedAsync(async () =>
                {
                    _db.WriteOffs.Remove(item);
                    await _db.SaveChangesAsync();
                });

                WriteOffs.Remove(item);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }
    }
}
