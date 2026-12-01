using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using ClosedXML.Excel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InventoryOfEquipmentInAPolyclinic.Models;
using InventoryOfEquipmentInAPolyclinic.Services;
using InventoryOfEquipmentInAPolyclinic.Services.Data;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SkiaSharp;

namespace InventoryOfEquipmentInAPolyclinic.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly AppDbContext _db;

        // Коллекция для DataGrid
        [ObservableProperty]
        private ObservableCollection<EquipmentDisplay> _equipmentsDisplay;

        [ObservableProperty]
        private ObservableCollection<Equipment> _equipments;

        // Выбранный элемент
        [ObservableProperty]
        private EquipmentDisplay? _selectedEquipment;

        // Коллекции для ComboBox
        [ObservableProperty]
        private ObservableCollection<EquipmentStatus> _statuses;
        [ObservableProperty]
        private ObservableCollection<Cabinet> _cabinets;
        [ObservableProperty]
        private ObservableCollection<Employee> _employees;

        // Выбранные значения в ComboBox для нового оборудования
        [ObservableProperty] private EquipmentStatus? _selectedStatus;
        [ObservableProperty] private Cabinet? _selectedCabinet;
        [ObservableProperty] private Employee? _selectedEmployee;

        [ObservableProperty] private string _newName = string.Empty;
        [ObservableProperty] private string _newModel = string.Empty;

        [ObservableProperty]
        private string _searchText = string.Empty;

        private List<EquipmentDisplay> _allEquipments = new();

        [ObservableProperty] private int _totalEquipmentCount;
        [ObservableProperty] private int _inRepairCount;
        [ObservableProperty] private int _inUseCount;
        [ObservableProperty] private int _writtenOffCount;

        // Свойства для кабинетов
        [ObservableProperty] private string _newCabinetName = string.Empty;
        [ObservableProperty] private int _newCabinetFloor = 1;
        [ObservableProperty] private string _newCabinetNumber = string.Empty;

        // Свойства для сотрудников
        [ObservableProperty] private string _newEmployeeName = string.Empty;
        [ObservableProperty] private Position? _selectedPosition;
        [ObservableProperty] private Department? _selectedDepartment;

        // Коллекции для ComboBox в справочниках
        [ObservableProperty] private ObservableCollection<Position> _positions;
        [ObservableProperty] private ObservableCollection<Department> _departments;

        // Серии для круговой диаграммы (Статусы)
        [ObservableProperty] private ISeries[] _statusSeries;

        // Серии для столбчатой диаграммы (Кабинеты)
        [ObservableProperty] private ISeries[] _cabinetSeries;
        [ObservableProperty] private Axis[] _cabinetXAxes;

        [ObservableProperty] private string _currentUserName;
        [ObservableProperty] private string _currentUserRole;
        [ObservableProperty] private bool _isAdmin;

        [ObservableProperty] private ObservableCollection<AuditLog> _auditLogs;

        [ObservableProperty] private string _toastMessage = string.Empty;
        [ObservableProperty] private bool _isToastVisible;

        private System.Windows.Threading.DispatcherTimer _toastTimer;

        [ObservableProperty] private EquipmentStatus? _selectedEquipmentStatus;

        [ObservableProperty] private ObservableCollection<Maintenance> _maintenances;
        [ObservableProperty] private string _newMaintenanceType = "плановое";
        [ObservableProperty] private DateTime _newMaintenanceDate = DateTime.Now;
        [ObservableProperty] private string _newMaintenanceComment = string.Empty;

        [ObservableProperty] private ObservableCollection<Supplier> _suppliers = new();
        [ObservableProperty] private Supplier? _selectedSupplier;
        [ObservableProperty] private string _newSupplierName = string.Empty;
        [ObservableProperty] private string _newSupplierInn = string.Empty;

        public SuppliersViewModel SuppliersVm { get; }

        public ContractsViewModel ContractsVm { get; }
        public RepairsViewModel RepairsVm { get; }
        public ConsumablesViewModel ConsumablesVm { get; }
        public WarehouseViewModel WarehouseVm { get; }
        public WriteOffsViewModel WriteOffsVm { get; }
        public InventoryViewModel InventoryVm { get; }

        // Конструктор для XAML (создает свой контекст)
        public MainViewModel() : this(new AppDbContext())
        {
        }

        // Основной конструктор
        public MainViewModel(AppDbContext db)
        {
            _db = db;
            EquipmentsDisplay = new ObservableCollection<EquipmentDisplay>();
            Statuses = new ObservableCollection<EquipmentStatus>();
            Cabinets = new ObservableCollection<Cabinet>();
            Employees = new ObservableCollection<Employee>();
            Positions = new ObservableCollection<Position>();
            Departments = new ObservableCollection<Department>();
            Maintenances = new ObservableCollection<Maintenance>();

            StatusSeries = Array.Empty<ISeries>();
            CabinetSeries = Array.Empty<ISeries>();
            CabinetXAxes = Array.Empty<Axis>();

            AuditLogs = new ObservableCollection<AuditLog>();

            SuppliersVm = new SuppliersViewModel(db);

            // Создаём экраны для остальных таблиц; данные они загружают сами
            ContractsVm = new ContractsViewModel(db);
            RepairsVm = new RepairsViewModel(db);
            ConsumablesVm = new ConsumablesViewModel(db);
            WarehouseVm = new WarehouseViewModel(db);
            WriteOffsVm = new WriteOffsViewModel(db);
            InventoryVm = new InventoryViewModel(db);

            if (App.CurrentUser != null)
            {
                CurrentUserName = App.CurrentUser.Username;
                CurrentUserRole = App.CurrentUser.Role;
                IsAdmin = CurrentUserRole == "Admin";
            }

            _toastTimer = new System.Windows.Threading.DispatcherTimer();
            _toastTimer.Interval = TimeSpan.FromSeconds(3);
            _toastTimer.Tick += (s, e) =>
            {
                IsToastVisible = false;
                _toastTimer.Stop();
            };

            _ = LoadDataAsync();
        }

        // Загрузка данных из MariaDB
        public async Task LoadDataAsync()
        {
            try
            {
                var data = await _db.RunSerializedAsync(async () =>
                {
                    // Загружаем справочники для ComboBox
                    var statuses = await _db.Statuses.ToListAsync();
                    var cabinets = await _db.Cabinets.ToListAsync();
                    var employees = await _db.Employees.ToListAsync();
                    var positions = await _db.Positions.ToListAsync();
                    var departments = await _db.Departments.ToListAsync();
                    var logs = await _db.AuditLogs
                        .OrderByDescending(l => l.Timestamp)
                        .Take(100)
                        .ToListAsync();

                    // Загружаем ТО только для выбранного оборудования
                    var selectedEquipmentId = SelectedEquipment?.Id;
                    var maintenances = selectedEquipmentId == null
                        ? new List<Maintenance>()
                        : await _db.Maintenances
                            .Where(m => m.EquipmentId == selectedEquipmentId)
                            .OrderByDescending(m => m.DateTo)
                            .ToListAsync();

                    // Загружаем само оборудование с "JOIN"
                    var equipments = await _db.Equipments
                        .Select(eq => new EquipmentDisplay
                        {
                            Id = eq.Id,
                            Name = eq.Nazvanie,                    
                            Model = eq.Model ?? string.Empty,
                            SerialNumber = eq.SeriyniyNomer,       
                            StatusName = _db.Statuses.Where(s => s.Id == eq.StatusId).Select(s => s.Name).FirstOrDefault() ?? string.Empty,
                            CabinetName = _db.Cabinets.Where(c => c.Id == eq.MestoId).Select(c => c.Name).FirstOrDefault() ?? string.Empty, 
                            EmployeeName = _db.Employees.Where(emp => emp.Id == eq.OtvetstvennyyId).Select(emp => emp.FullName).FirstOrDefault() ?? string.Empty,
                            OriginalEquipment = eq,
                            CommissionDate = eq.DataVvoda ?? DateTime.Now,
                            ServiceLife = eq.SrokSluzhby ?? 5             
                        })
                        .ToListAsync();

                    return new
                    {
                        statuses,
                        cabinets,
                        employees,
                        positions,
                        departments,
                        logs,
                        maintenances,
                        equipments
                    };
                });

                // Работа с ObservableCollection — только в UI-потоке (после await возвращаемся в него)
                Positions.Clear(); foreach (var p in data.positions) Positions.Add(p);
                Departments.Clear(); foreach (var d in data.departments) Departments.Add(d);

                Statuses.Clear(); foreach (var s in data.statuses) Statuses.Add(s);
                Cabinets.Clear(); foreach (var c in data.cabinets) Cabinets.Add(c);
                Employees.Clear(); foreach (var e in data.employees) Employees.Add(e);

                AuditLogs.Clear();
                foreach (var log in data.logs) AuditLogs.Add(log);

                Maintenances.Clear();
                foreach (var item in data.maintenances) Maintenances.Add(item);

                // Устанавливаем значения по умолчанию (первый элемент)
                SelectedStatus = Statuses.FirstOrDefault();
                SelectedCabinet = Cabinets.FirstOrDefault();
                SelectedEmployee = Employees.FirstOrDefault();

                _allEquipments = data.equipments;

                FilterEquipments();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void FilterEquipments()
        {
            EquipmentsDisplay.Clear();
            var filtered = string.IsNullOrWhiteSpace(SearchText)
                ? _allEquipments
                : _allEquipments.Where(e =>
                    (e.Name?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (e.Model?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (e.SerialNumber?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (e.EmployeeName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (e.CabinetName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (e.StatusName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false)
                    ).ToList();

            foreach (var item in filtered)
            {
                EquipmentsDisplay.Add(item);
            }

            UpdateStatistics();
            UpdateCharts();
        }

        private void UpdateStatistics()
        {
            TotalEquipmentCount = _allEquipments.Count;
            InRepairCount = _allEquipments.Count(e => e.StatusName == "На ремонте");
            InUseCount = _allEquipments.Count(e => e.StatusName == "В эксплуатации");
            WrittenOffCount = _allEquipments.Count(e => e.StatusName == "списано");
        }

        private void UpdateCharts()
        {
            var statusGroups = _allEquipments
                .GroupBy(e => e.StatusName)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .ToList();

            var cabinetGroups = _allEquipments
                .GroupBy(e => e.CabinetName)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .Take(5)
                .ToList();

            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                StatusSeries = statusGroups.Select(g => (ISeries)new PieSeries<int>
                {
                    Values = new[] { g.Count },
                    Name = g.Name,
                    DataLabelsPaint = new SolidColorPaint(SKColors.White),
                    DataLabelsSize = 14,
                    DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle
                }).ToArray();

                CabinetSeries = new ISeries[]
                {
                    new ColumnSeries<int>
                    {
                        Values = cabinetGroups.Select(g => g.Count).ToArray(),
                        Fill = new SolidColorPaint(new SKColor(52, 152, 219)),
                        Name = "Оборудование"
                    }
                };

                CabinetXAxes = new[]
                {
                    new Axis
                    {
                        Labels = cabinetGroups.Select(g => g.Name).ToArray(),
                        LabelsRotation = 15,
                        TextSize = 12
                    }
                };
            });
        }

        [RelayCommand]
        private async Task LoadSuppliersAsync()
        {
            var list = await _db.RunSerializedAsync(() => _db.Suppliers.ToListAsync());
            Suppliers = new ObservableCollection<Supplier>(list);
        }

        [RelayCommand]
        private async Task AddSupplierAsync()
        {
            if (string.IsNullOrWhiteSpace(NewSupplierName)) return;
            var s = new Supplier { Nazvanie = NewSupplierName, Inn = NewSupplierInn };

            await _db.RunSerializedAsync(async () =>
            {
                _db.Suppliers.Add(s);
                await _db.SaveChangesAsync();
            });

            Suppliers.Add(s);
            NewSupplierName = NewSupplierInn = string.Empty;
        }

        [RelayCommand]
        private async Task UpdateSupplierAsync()
        {
            if (SelectedSupplier == null) return;
            await _db.RunSerializedAsync(() => _db.SaveChangesAsync());
        }

        [RelayCommand]
        private async Task DeleteSupplierAsync()
        {
            if (SelectedSupplier == null) return;

            await _db.RunSerializedAsync(async () =>
            {
                _db.Suppliers.Remove(SelectedSupplier);
                await _db.SaveChangesAsync();
            });

            Suppliers.Remove(SelectedSupplier);
        }

        public void ShowToast(string message)
        {
            ToastMessage = message;
            IsToastVisible = true;
            _toastTimer.Stop();
            _toastTimer.Start();
        }

        [RelayCommand]
        private async Task UpdateStatusAsync()
        {
            if (SelectedEquipment == null || SelectedEquipmentStatus == null) return;

            try
            {
                var original = SelectedEquipment.OriginalEquipment;
                if (original == null) return;

                await _db.RunSerializedAsync(async () =>
                {
                    original.StatusId = SelectedEquipmentStatus.Id;
                    await _db.SaveChangesAsync();
                });

                SelectedEquipment.StatusName = SelectedEquipmentStatus.Name;

                OnPropertyChanged(nameof(SelectedEquipment));

                ShowToast($"Статус изменен на '{SelectedEquipmentStatus.Name}'");
                UpdateStatistics();
                UpdateCharts();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task AddEquipmentAsync()
        {
            if (string.IsNullOrWhiteSpace(NewName) || SelectedStatus == null || SelectedCabinet == null || SelectedEmployee == null)
            {
                System.Windows.MessageBox.Show("Заполните название и выберите значения из списков!");
                return;
            }

            try
            {
                var newItem = new Equipment
                {
                    Nazvanie = NewName,
                    Model = NewModel,
                    StatusId = SelectedStatus.Id,
                    MestoId = SelectedCabinet.Id,
                    OtvetstvennyyId = SelectedEmployee.Id,
                    DataVypuska = DateTime.Now,
                    DataVvoda = DateTime.Now,
                    SrokSluzhby = 5,
                    SeriyniyNomer = "SN-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper()
                };

                await _db.RunSerializedAsync(async () =>
                {
                    _db.Equipments.Add(newItem);
                    _db.AuditLogs.Add(new AuditLog
                    {
                        Username = App.CurrentUser?.Username ?? "Unknown",
                        Action = "Добавление",
                        Details = $"Добавлено оборудование: {NewName} ({NewModel})"
                    });
                    await _db.SaveChangesAsync();
                });
                ShowToast("Оборудование успешно добавлено!!!");

                NewName = string.Empty;
                NewModel = string.Empty;
                await LoadDataAsync();
            }
            catch (Exception ex)
            {
                string realError = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                System.Windows.MessageBox.Show($"Ошибка добавления: {realError}");
            }
        }

        [RelayCommand]
        private async Task DeleteEquipmentAsync()
        {
            if (!IsAdmin)
            {
                System.Windows.MessageBox.Show("У вас нет прав на удаление оборудования. Обратитесь к администратору.", "Доступ запрещен", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedEquipment == null) return;

            var result = System.Windows.MessageBox.Show($"Удалить {SelectedEquipment.Name}?", "Подтверждение", System.Windows.MessageBoxButton.YesNo);
            if (result == System.Windows.MessageBoxResult.Yes)
            {
                try
                {
                    var original = SelectedEquipment.OriginalEquipment;
                    if (original == null) return;

                    await _db.RunSerializedAsync(async () =>
                    {
                        _db.Equipments.Remove(original);
                        _db.AuditLogs.Add(new AuditLog
                        {
                            Username = App.CurrentUser?.Username ?? "Unknown",
                            Action = "Удаление",
                            Details = $"Удалено оборудование: {SelectedEquipment.Name} ({SelectedEquipment.Model})"
                        });
                        await _db.SaveChangesAsync();
                    });

                    await LoadDataAsync();
                    ShowToast("Оборудование удалено!!!");
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        partial void OnSearchTextChanged(string value)
        {
            FilterEquipments();
        }

        [RelayCommand]
        private async Task SaveChangesAsync()
        {
            try
            {
                // Валидация выполняется до обращения к БД, чтобы не держать блокировку
                foreach (var displayItem in EquipmentsDisplay)
                {
                    if (displayItem.OriginalEquipment != null && string.IsNullOrWhiteSpace(displayItem.Name))
                    {
                        System.Windows.MessageBox.Show("Название оборудования не может быть пустым!", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                        // LoadDataAsync вызывается вне очереди, иначе была бы взаимоблокировка
                        await LoadDataAsync();
                        return;
                    }
                }

                await _db.RunSerializedAsync(async () =>
                {
                    foreach (var displayItem in EquipmentsDisplay)
                    {
                        if (displayItem.OriginalEquipment != null)
                        {
                            // Обновляем новые поля
                            displayItem.OriginalEquipment.Nazvanie = displayItem.Name;
                            displayItem.OriginalEquipment.Model = displayItem.Model;
                            displayItem.OriginalEquipment.SeriyniyNomer = displayItem.SerialNumber;
                        }
                    }

                    await _db.SaveChangesAsync();
                });
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        [RelayCommand]
        private void ExportToExcel()
        {
            try
            {
                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Оборудование");

                worksheet.Cell(1, 1).Value = "ID";
                worksheet.Cell(1, 2).Value = "Название";
                worksheet.Cell(1, 3).Value = "Модель";
                worksheet.Cell(1, 4).Value = "Серийный номер";
                worksheet.Cell(1, 5).Value = "Статус";
                worksheet.Cell(1, 6).Value = "Кабинет";
                worksheet.Cell(1, 7).Value = "Сотрудник";

                for (int i = 0; i < _allEquipments.Count; i++)
                {
                    var item = _allEquipments[i];
                    worksheet.Cell(i + 2, 1).Value = item.Id;
                    worksheet.Cell(i + 2, 2).Value = item.Name;
                    worksheet.Cell(i + 2, 3).Value = item.Model;
                    worksheet.Cell(i + 2, 4).Value = item.SerialNumber;
                    worksheet.Cell(i + 2, 5).Value = item.StatusName;
                    worksheet.Cell(i + 2, 6).Value = item.CabinetName;
                    worksheet.Cell(i + 2, 7).Value = item.EmployeeName;
                }

                worksheet.Columns().AdjustToContents();

                string filePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Оборудование.xlsx");
                workbook.SaveAs(filePath);
                System.Windows.MessageBox.Show($"Сохранено в {filePath}");
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка экспорта: {ex.Message}");
            }
        }

        [RelayCommand]
        private void ExportToPdf()
        {
            try
            {
                var dataToExport = EquipmentsDisplay.ToList();

                if (!dataToExport.Any())
                {
                    System.Windows.MessageBox.Show("Нет данных для экспорта.");
                    return;
                }

                QuestPDF.Settings.License = LicenseType.Community;

                string filePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Оборудование.pdf");

                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(1, Unit.Centimetre);
                        page.DefaultTextStyle(x => x.FontSize(10));

                        page.Header().Text("Список оборудования").SemiBold().FontSize(20).FontColor(Colors.Blue.Darken2);

                        page.Content().PaddingVertical(10).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(30);
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("ID").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Название").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Модель").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("SN").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Статус").Bold();
                            });

                            foreach (var item in _allEquipments)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.Id.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.Name);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.Model);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.SerialNumber);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.StatusName);
                            }
                        });
                    });
                }).GeneratePdf(filePath);

                System.Windows.MessageBox.Show($"PDF сохранен в {filePath}");
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка PDF: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task AddCabinetAsync()
        {
            if (string.IsNullOrWhiteSpace(NewCabinetName)) return;

            var newCab = new Cabinet
            {
                Name = NewCabinetName,
                Floor = NewCabinetFloor,
                CabinetNumber = NewCabinetNumber,
            };

            await _db.RunSerializedAsync(async () =>
            {
                _db.Cabinets.Add(newCab);
                await _db.SaveChangesAsync();
            });

            Cabinets.Add(newCab);
            NewCabinetName = string.Empty;
            NewCabinetNumber = string.Empty;
        }

        [RelayCommand]
        private async Task AddEmployeeAsync()
        {
            if (string.IsNullOrWhiteSpace(NewEmployeeName) || SelectedPosition == null || SelectedDepartment == null)
            {
                MessageBox.Show("Заполните ФИО и выберите должность/подразделение");
                return;
            }

            var newEmp = new Employee
            {
                FullName = NewEmployeeName,
                PositionId = SelectedPosition.Id,
                DepartmentId = SelectedDepartment.Id
            };

            await _db.RunSerializedAsync(async () =>
            {
                _db.Employees.Add(newEmp);
                await _db.SaveChangesAsync();
            });

            Employees.Add(newEmp);
            NewEmployeeName = string.Empty;
        }

        [RelayCommand]
        private async Task MarkAsRepairAsync()
        {
            if (SelectedEquipment == null) return;
        }

        [RelayCommand]
        private void CreateBackup()
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "JSON Backup (*.json)|*.json",
                FileName = $"backup_{DateTime.Now:yyyyMMdd_HHmmss}.json"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    BackupService.SaveBackup(dialog.FileName);
                    ShowToast("Резервная копия успешно создана!");
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Ошибка бэкапа: {ex.Message}");
                }
            }
        }

        [RelayCommand]
        private async Task RestoreBackupAsync()
        {
            if (!IsAdmin)
            {
                System.Windows.MessageBox.Show("Только администратор может восстанавливать базу!");
                return;
            }

            var dialog = new Microsoft.Win32.OpenFileDialog { Filter = "JSON Backup (*.json)|*.json" };
            if (dialog.ShowDialog() == true)
            {
                var result = System.Windows.MessageBox.Show(
                    "ВНИМАНИЕ! Все текущие данные будут заменены данными из бэкапа. Продолжить?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        BackupService.RestoreBackup(dialog.FileName);
                        await LoadDataAsync();
                        ShowToast("База данных успешно восстановлена!");
                    }
                    catch (Exception ex)
                    {
                        System.Windows.MessageBox.Show($"Ошибка восстановления: {ex.Message}");
                    }
                }
            }
        }

        [RelayCommand]
        private async Task ImportFromExcelAsync()
        {
            if (!IsAdmin)
            {
                System.Windows.MessageBox.Show("Только администратор может импортировать данные!!!", "Доступ запрещен");
                return;
            }

            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                Title = "Выберите файл для импорта"
            };

            if (dialog.ShowDialog() != true) return;

            try
            {
                int successCount = 0;
                int errorCount = 0;

                using var workbook = new XLWorkbook(dialog.FileName);
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RangeUsed().RowsUsed().Skip(1);

                await _db.RunSerializedAsync(async () =>
                {
                    foreach (var row in rows)
                    {
                        try
                        {
                            string name = row.Cell(1).GetString();
                            string model = row.Cell(2).GetString();
                            string serial = row.Cell(3).GetString();

                            if (string.IsNullOrWhiteSpace(name)) continue;

                            int statusId = row.Cell(4).TryGetValue<int>(out var s) ? s : 1;
                            int cabinetId = row.Cell(5).TryGetValue<int>(out var c) ? c : 1;
                            int employeeId = row.Cell(6).TryGetValue<int>(out var e) ? e : 1;
                            DateTime commissionDate = row.Cell(7).TryGetValue<DateTime>(out var d) ? d : DateTime.Now;
                            int serviceLife = row.Cell(8).TryGetValue<int>(out var l) ? l : 5;

                            var newEquipment = new Equipment
                            {
                                Nazvanie = name,
                                Model = model,
                                SeriyniyNomer = serial,
                                StatusId = statusId,
                                MestoId = cabinetId,
                                OtvetstvennyyId = employeeId,
                                DataVvoda = commissionDate,
                                DataVypuska = commissionDate,
                                SrokSluzhby = serviceLife
                            };

                            _db.Equipments.Add(newEquipment);
                            successCount++;
                        }
                        catch
                        {
                            errorCount++;
                        }
                    }

                    await _db.SaveChangesAsync();

                    _db.AuditLogs.Add(new AuditLog
                    {
                        Username = App.CurrentUser?.Username ?? "Unknown",
                        Action = "Импорт",
                        Details = $"Импортировано из Excel: {successCount} записей. Ошибок: {errorCount}"
                    });
                    await _db.SaveChangesAsync();
                }); // конец RunSerializedAsync

                // Обновление UI — уже после освобождения блокировки контекста
                await LoadDataAsync();
                ShowToast($"Импорт завершен! Добавлено: {successCount}. Ошибок: {errorCount}");
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка импорта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void GenerateWriteOffAct()
        {
            if (SelectedEquipment == null)
            {
                System.Windows.MessageBox.Show("Выберите оборудование для списания!");
                return;
            }

            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "PDF Document (*.pdf)|*.pdf",
                FileName = $"Акт_списания_{SelectedEquipment.Name}_{DateTime.Now:yyyyMMdd}.pdf"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    PdfService.GenerateWriteOffAct(SelectedEquipment, dialog.FileName);
                    ShowToast("Акт списания успешно сгенерирован!!!");

                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Ошибка генерации PDF: {ex.Message}");
                }
            }
        }

        [RelayCommand]
        private async Task AddMaintenanceAsync()
        {
            if (SelectedEquipment == null) return;

            var newTo = new Maintenance
            {
                EquipmentId = SelectedEquipment.Id,
                DateTo = NewMaintenanceDate,
                DateNext = NewMaintenanceDate.AddMonths(6),
                Type = NewMaintenanceType,
                Comment = NewMaintenanceComment
            };

            await _db.RunSerializedAsync(async () =>
            {
                _db.Maintenances.Add(newTo);
                await _db.SaveChangesAsync();
            });

            Maintenances.Insert(0, newTo);
            NewMaintenanceComment = string.Empty;
            ShowToast("Запись о ТО добавлена!!!");
        }
    }
}