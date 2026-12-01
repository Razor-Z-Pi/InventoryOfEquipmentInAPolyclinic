using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfEquipmentInAPolyclinic.Models
{
    public class Manufacturer
    {
        [Key] public int Id { get; set; }
        public string Nazvanie { get; set; } = string.Empty;
        public string? Strana { get; set; }
        public string? Kontakt { get; set; }
        public ICollection<Equipment> Equipments { get; set; } = new List<Equipment>();
    }
}
