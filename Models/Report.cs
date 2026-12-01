using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfEquipmentInAPolyclinic.Models
{
    public class Report
    {
        [Key] public int Id { get; set; }
        public string? TipOtcheta { get; set; }
        public DateTime DataFormirovaniya { get; set; }
        public string? Parametry { get; set; }
        public string? PutKFailu { get; set; }
    }
}
