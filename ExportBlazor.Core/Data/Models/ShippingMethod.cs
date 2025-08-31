using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExportBlazer.Data.Models
{
    // ShippingMethod Entity
    public class ShippingMethod : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BaseRate { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal RatePerKg { get; set; }

        public int EstimatedDays { get; set; }

        public bool IsInternational { get; set; }
    }
}