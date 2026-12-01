using System.IO;
using System.Text.Json;
using InventoryOfEquipmentInAPolyclinic.Services.Data;

namespace InventoryOfEquipmentInAPolyclinic.Services
{
    public static class BackupService
    {
        public static void SaveBackup(string filePath)
        {
            using var db = new AppDbContext();
            // Сериализуем все таблицы (можно ограничиться основными)
            var backupData = new
            {
                Equipments = db.Equipments.ToList(),
                Statuses = db.Statuses.ToList(),
                Cabinets = db.Cabinets.ToList(),
                Employees = db.Employees.ToList(),
                Suppliers = db.Suppliers.ToList()
            };

            var json = JsonSerializer.Serialize(backupData, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        public static void RestoreBackup(string filePath)
        {
            var json = File.ReadAllText(filePath);
        }
    }
}