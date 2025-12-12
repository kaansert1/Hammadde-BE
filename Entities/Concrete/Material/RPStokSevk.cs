using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace Entities.Concrete.Material
{
    [Table("_RP_Stok_Sevk")]
    public class RPStokSevk : IEntity
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("stok_kodu")]
        [StringLength(50)]
        public string StokKodu { get; set; }

        [Required]
        [Column("miktar")]
        public decimal Miktar { get; set; }

        [Column("created_date")]
        public DateTime CreatedDate { get; set; }

        [Column("modified_date")]
        public DateTime? ModifiedDate { get; set; }

        [Column("deleted_date")]
        public DateTime? DeletedDate { get; set; }

        [Column("sevk_edildi")]
        public bool SevkEdildi { get; set; }
    }
}