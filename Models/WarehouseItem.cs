using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfEquipmentInAPolyclinic.Models
{
    public class WarehouseItem
    {
        [Key] public int Id { get; set; }
        public string Nazvanie { get; set; } = string.Empty;
        public string? Model { get; set; }
        public int Kolichestvo { get; set; }
        public decimal Cena { get; set; }
        public int? PostavshhikId { get; set; }
        public Supplier? Postavshhik { get; set; }
    }
}
