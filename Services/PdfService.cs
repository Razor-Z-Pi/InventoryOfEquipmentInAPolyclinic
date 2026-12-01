using System;
using InventoryOfEquipmentInAPolyclinic.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace InventoryOfEquipmentInAPolyclinic.Services
{
    public static class PdfService
    {
        public static void GenerateWriteOffAct(EquipmentDisplay equipment, string filePath)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Text("АКТ СПИСАНИЯ ОБОРУДОВАНИЯ").SemiBold().FontSize(18).FontColor(Colors.Black);

                    page.Content().PaddingVertical(20).Column(col =>
                    {
                        col.Item().Text($"Дата составления: {DateTime.Now:dd.MM.yyyy}");
                        col.Item().Text($"Наименование: {equipment.Name}");
                        col.Item().Text($"Модель: {equipment.Model}");
                        col.Item().Text($"Серийный номер: {equipment.SerialNumber}");
                        col.Item().Text($"Кабинет: {equipment.CabinetName}");
                        col.Item().Text($"Ответственный: {equipment.EmployeeName}");
                        col.Item().PaddingTop(15).Text($"Текущий статус: {equipment.StatusName}");
                        col.Item().PaddingTop(30).Text("Причина списания: _______________________________________________________");
                        col.Item().PaddingTop(30).Text("Подпись комиссии: _____________________ / _____________________");
                    });
                });
            }).GeneratePdf(filePath);
        }
    }
}