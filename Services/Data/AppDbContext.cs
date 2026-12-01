using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using InventoryOfEquipmentInAPolyclinic.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryOfEquipmentInAPolyclinic.Services.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Building> Buildings { get; set; }
        public DbSet<Cabinet> Cabinets { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<EquipmentStatus> Statuses { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Maintenance> Maintenances { get; set; }
        public DbSet<EquipmentType> EquipmentTypes { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Repair> Repairs { get; set; }
        public DbSet<Consumable> Consumables { get; set; }
        public DbSet<WriteOff> WriteOffs { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<InventoryStatement> InventoryStatements { get; set; }
        public DbSet<WarehouseItem> WarehouseItems { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<DefectiveSupply> DefectiveSupplies { get; set; }

        public DbSet<User> Users { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        private readonly SemaphoreSlim _dbLock = new(1, 1);

        /// <summary>
        /// Выполняет операцию с БД, дожидаясь освобождения контекста, и возвращает результат.
        /// </summary>
        public async Task<T> RunSerializedAsync<T>(Func<Task<T>> operation)
        {
            await _dbLock.WaitAsync();
            try
            {
                return await operation();
            }
            finally
            {
                _dbLock.Release();
            }
        }

        /// <summary>
        /// Выполняет операцию с БД, дожидаясь освобождения контекста.
        /// </summary>
        public async Task RunSerializedAsync(Func<Task> operation)
        {
            await _dbLock.WaitAsync();
            try
            {
                await operation();
            }
            finally
            {
                _dbLock.Release();
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string connectionString = ConfigService.GetConnectionString();
                optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Настройка связи Здание -> Кабинеты (Один ко многим)
            modelBuilder.Entity<Cabinet>()
                .HasOne(c => c.Building)
                .WithMany(b => b.Cabinets)
                .HasForeignKey(c => c.BuildingId)
                .OnDelete(DeleteBehavior.Restrict);

            // Настройка связи Сотрудник -> Должность/Подразделение
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Position)
                .WithMany(p => p.Employees)
                .HasForeignKey(e => e.PositionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Настройка связи Оборудование -> Техобслуживание
            modelBuilder.Entity<Maintenance>()
                .HasOne(m => m.Equipment)
                .WithMany(e => e.Maintenances)
                .HasForeignKey(m => m.EquipmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Здания
            modelBuilder.Entity<Building>().HasData(
                new Building { Id = 1, Address = "Г. Абакан, ул. Джугашвили, 67" }
            );

            // Должности
            modelBuilder.Entity<Position>().HasData(
                new Position { Id = 1, Name = "Старшая медсестра" },
                new Position { Id = 2, Name = "Врач-терапевт" },
                new Position { Id = 3, Name = "Врач-гинеколог" },
                new Position { Id = 4, Name = "Главврач" }
            );

            // Подразделения
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Отделение ультразвуковой диагностики" },
                new Department { Id = 2, Name = "Отделение функциональной диагностики" },
                new Department { Id = 3, Name = "Мужская консультация" },
                new Department { Id = 4, Name = "Административно-управленческий персонал (АУП)" }
            );

            // Статусы оборудования
            modelBuilder.Entity<EquipmentStatus>().HasData(
                new EquipmentStatus { Id = 1, Name = "В эксплуатации" },
                new EquipmentStatus { Id = 2, Name = "На ремонте" },
                new EquipmentStatus { Id = 3, Name = "списано" }
            );

            // Кабинеты
            modelBuilder.Entity<Cabinet>().HasData(
                new Cabinet { Id = 1, BuildingId = 1, Name = "Кабинет терапевта", Floor = 3, CabinetNumber = "301" },
                new Cabinet { Id = 2, BuildingId = 1, Name = "Кабинет гинеколога", Floor = 3, CabinetNumber = "314" },
                new Cabinet { Id = 3, BuildingId = 1, Name = "Лаборатория", Floor = 1, CabinetNumber = "108" },
                new Cabinet { Id = 4, BuildingId = 1, Name = "Стерилизационная", Floor = 1, CabinetNumber = "111" }
            );

            // Сотрудники
            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, FullName = "Иванова Мария Петровна", PositionId = 1, DepartmentId = 1 },
                new Employee { Id = 2, FullName = "Козлов Иван Валерьевич", PositionId = 2, DepartmentId = 2 },
                new Employee { Id = 3, FullName = "Тимошенко Пётр Игоревич", PositionId = 3, DepartmentId = 3 },
                new Employee { Id = 4, FullName = "Глухарев Акакий Иоанович", PositionId = 4, DepartmentId = 4 }
            );

            // Пользователи
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin", PasswordHash = "admin123", Role = "Admin" },
                new User { Id = 2, Username = "user", PasswordHash = "user123", Role = "User" }
            );

            modelBuilder.Entity<Equipment>()
                .HasOne(e => e.Tip).WithMany(t => t.Equipments)
                .HasForeignKey(e => e.TipId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Equipment>()
                .HasOne(e => e.Proizvoditel).WithMany(m => m.Equipments)
                .HasForeignKey(e => e.ProizvoditelId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contract>()
                .HasOne(c => c.Postavshhik).WithMany(s => s.Contracts)
                .HasForeignKey(c => c.PostavshhikId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Repair>()
                .HasOne(r => r.Oborudovanie).WithMany(e => e.Remonty)
                .HasForeignKey(r => r.OborudovanieId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Repair>()
                .HasOne(r => r.Ispolnitel).WithMany()
                .HasForeignKey(r => r.IspolnitelId).OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Consumable>()
                .HasOne(c => c.Postavshhik).WithMany(s => s.Consumables)
                .HasForeignKey(c => c.PostavshhikId).OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<WriteOff>()
                .HasOne(w => w.Oborudovanie).WithMany(e => e.WriteOffs)
                .HasForeignKey(w => w.OborudovanieId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<InventoryStatement>()
                .HasOne(s => s.Inventarizaciya).WithMany(i => i.Statements)
                .HasForeignKey(s => s.InventarizaciyaId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<InventoryStatement>()
                .HasOne(s => s.Oborudovanie).WithMany(e => e.InventoryStatements)
                .HasForeignKey(s => s.OborudovanieId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WarehouseItem>()
                .HasOne(w => w.Postavshhik).WithMany()
                .HasForeignKey(w => w.PostavshhikId).OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<DefectiveSupply>()
                .HasOne(d => d.Oborudovanie).WithMany(e => e.DefectiveSupplies)
                .HasForeignKey(d => d.OborudovanieId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DefectiveSupply>()
                .HasOne(d => d.Postavshhik).WithMany(s => s.DefectiveSupplies)
                .HasForeignKey(d => d.PostavshhikId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EquipmentType>().HasData(
                new EquipmentType { Id = 1, Nazvanie = "Диагностическое", Opisanie = "УЗИ, ЭКГ, МРТ" },
                new EquipmentType { Id = 2, Nazvanie = "Лабораторное", Opisanie = "Анализаторы, центрифуги" },
                new EquipmentType { Id = 3, Nazvanie = "Хирургическое", Opisanie = "Скальпели, аппараты ИВЛ" }
            );

            modelBuilder.Entity<Manufacturer>().HasData(
                new Manufacturer { Id = 1, Nazvanie = "Mindray", Strana = "Китай" },
                new Manufacturer { Id = 2, Nazvanie = "SCHILLER", Strana = "Швейцария" },
                new Manufacturer { Id = 3, Nazvanie = "Omron", Strana = "Япония" }
            );

            modelBuilder.Entity<Supplier>().HasData(
                new Supplier { Id = 1, Nazvanie = "ООО МедТехника", Inn = "1901234567", Telefon = "+7-900-000-00-01" },
                new Supplier { Id = 2, Nazvanie = "АО Медизделия", Inn = "1907654321", Telefon = "+7-900-000-00-02" }
            );
        }
    }
}
