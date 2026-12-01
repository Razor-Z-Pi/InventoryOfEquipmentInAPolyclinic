using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfEquipmentInAPolyclinic.Models
{
    public class Supplier
    {
        [Key] public int Id { get; set; }
        public string Nazvanie { get; set; } = string.Empty;
        public string? Inn { get; set; }
        public string? Telefon { get; set; }
        public string? Email { get; set; }
        public string? Adres { get; set; }
        public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
        public ICollection<Consumable> Consumables { get; set; } = new List<Consumable>();
        public ICollection<DefectiveSupply> DefectiveSupplies { get; set; } = new List<DefectiveSupply>();
    }
}
