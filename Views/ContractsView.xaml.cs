using System.Windows;
using System.Windows.Controls;
using InventoryOfEquipmentInAPolyclinic.ViewModels;

namespace InventoryOfEquipmentInAPolyclinic.Views
{
    /// <summary>
    /// Логика взаимодействия для ContractsView.xaml
    /// </summary>
    public partial class ContractsView : UserControl
    {
        public ContractsView()
        {
            InitializeComponent();
        }

        // Данные загружаются при открытии вкладки, а не при старте приложения:
        // не нагружаем БД запросами ко всем таблицам сразу.
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is ContractsViewModel vm && vm.LoadCommand.CanExecute(null))
            {
                vm.LoadCommand.Execute(null);
            }
        }
    }
}