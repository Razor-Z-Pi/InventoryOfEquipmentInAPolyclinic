using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfEquipmentInAPolyclinic.Models
{
    public class Repair
    {
        [Key] public int Id { get; set; }
        public int OborudovanieId { get; set; }
        public Equipment? Oborudovanie { get; set; }
        public DateTime DataNachala { get; set; }
        public DateTime? DataOkonchaniya { get; set; }
        public string? Opisanie { get; set; }
        public decimal Stoimost { get; set; }
        public int? IspolnitelId { get; set; }
        public Employee? Ispolnitel { get; set; }
    }
}
