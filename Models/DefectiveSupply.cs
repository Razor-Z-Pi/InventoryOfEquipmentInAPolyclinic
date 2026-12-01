using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfEquipmentInAPolyclinic.Models
{
    public class DefectiveSupply
    {
        [Key] public int Id { get; set; }
        public int OborudovanieId { get; set; }
        public Equipment? Oborudovanie { get; set; }
        public int PostavshhikId { get; set; }
        public Supplier? Postavshhik { get; set; }
        public DateTime? Data { get; set; }
        public string? Prichina { get; set; }
        public int? Kolichestvo { get; set; }
    }
}
