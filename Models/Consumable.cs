using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfEquipmentInAPolyclinic.Models
{
    public class Consumable
    {
        [Key] public int Id { get; set; }
        public string Nazvanie { get; set; } = string.Empty;
        public string? EdinicaIzmereniya { get; set; }
        public int? Oststok { get; set; }
        public int? MinOstatok { get; set; }
        public int? PostavshhikId { get; set; }
        public Supplier? Postavshhik { get; set; }
    }
}
