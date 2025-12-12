using System.ComponentModel.DataAnnotations;

namespace Entities.Dtos.Materials
{
    public class RPStokSevkRequest
    {
        [Required(ErrorMessage = "Stok kodu zorunludur")]
        [StringLength(50, ErrorMessage = "Stok kodu en fazla 50 karakter olabilir")]
        public string StokKodu { get; set; }

        [Required(ErrorMessage = "Miktar zorunludur")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Miktar 0'dan büyük olmalıdır")]
        public decimal Miktar { get; set; }
    }
}