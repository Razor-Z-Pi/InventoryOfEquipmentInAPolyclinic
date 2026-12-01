using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfEquipmentInAPolyclinic.Models
{
    public class InventoryStatement
    {
        [Key] public int Id { get; set; }
        public int InventarizaciyaId { get; set; }
        public Inventory? Inventarizaciya { get; set; }
        public int OborudovanieId { get; set; }
        public Equipment? Oborudovanie { get; set; }
        public bool Nalichie { get; set; }
        public string? Primechanie { get; set; }
    }
}
