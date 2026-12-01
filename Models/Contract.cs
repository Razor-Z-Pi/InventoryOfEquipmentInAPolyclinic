using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfEquipmentInAPolyclinic.Models
{
    public class Contract
    {
        [Key] public int Id { get; set; }
        public int PostavshhikId { get; set; }
        public Supplier? Postavshhik { get; set; }
        public string? NomerDogovora { get; set; }
        public DateTime DataDogovora { get; set; }
        public DateTime? SrokDeystviya { get; set; }
        public decimal Summa { get; set; }
    }
}
