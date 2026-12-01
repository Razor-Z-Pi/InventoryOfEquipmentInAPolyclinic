using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfEquipmentInAPolyclinic.Models
{
    public class WriteOff
    {
        [Key] public int Id { get; set; }
        public int OborudovanieId { get; set; }
        public Equipment? Oborudovanie { get; set; }
        public DateTime DataSpisaniya { get; set; }
        public string? Prichina { get; set; }
        public string? Dokument { get; set; }
    }
}
