using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfEquipmentInAPolyclinic.Models
{
    public class Inventory
    {
        [Key] public int Id { get; set; }
        public string? Nomer { get; set; }
        public DateTime DataNachala { get; set; }
        public DateTime? DataOkonchaniya { get; set; }
        public ICollection<InventoryStatement> Statements { get; set; } = new List<InventoryStatement>();
    }
}
