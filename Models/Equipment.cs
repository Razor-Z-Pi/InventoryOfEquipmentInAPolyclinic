using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryOfEquipmentInAPolyclinic.Models
{
    [Table("oborudovanie")]
    public class Equipment
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("nazvanie")]
        public string Nazvanie { get; set; } = string.Empty;

        [Column("model")]
        public string? Model { get; set; }

        [Column("serijnyj_nomer")]
        public string? SeriyniyNomer { get; set; }

        [Column("data_vypuska")]
        public DateTime? DataVypuska { get; set; }

        [Column("data_vvoda")]
        public DateTime? DataVvoda { get; set; }

        [Column("srok_sluzhby_let")]
        public int? SrokSluzhby { get; set; }

        [Column("status_id")]
        public int? StatusId { get; set; }

        [ForeignKey("StatusId")]
        public EquipmentStatus? Status { get; set; }

        [Column("mesto_id")]
        public int? MestoId { get; set; }

        [ForeignKey("MestoId")]
        public Cabinet? Mesto { get; set; }

        [Column("otvetstvennyj_id")]
        public int? OtvetstvennyyId { get; set; }

        [ForeignKey("OtvetstvennyyId")]
        public Employee? Otvetstvennyy { get; set; }

        [Column("tip_id")]
        public int? TipId { get; set; }

        [ForeignKey("TipId")]
        public EquipmentType? Tip { get; set; }

        [Column("proizvoditel_id")]
        public int? ProizvoditelId { get; set; }

        [ForeignKey("ProizvoditelId")]
        public Manufacturer? Proizvoditel { get; set; }

        // Навигационные свойства для новых таблиц
        public ICollection<Repair> Remonty { get; set; } = new List<Repair>();
        public ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();
        public ICollection<InventoryStatement> InventoryStatements { get; set; } = new List<InventoryStatement>();
        public ICollection<WriteOff> WriteOffs { get; set; } = new List<WriteOff>();
        public ICollection<DefectiveSupply> DefectiveSupplies { get; set; } = new List<DefectiveSupply>();
    }
}
