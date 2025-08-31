using System.ComponentModel.DataAnnotations.Schema;

namespace ExportBlazer.Data.Models
{
    // Many-to-Many relationship between Product and RawMaterial
    public class ProductRawMaterial : BaseEntity
    {
        public int ProductId { get; set; }
        public int RawMaterialId { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal QuantityRequired { get; set; } // Quantity of raw material needed per product unit

        // Navigation Properties
        public virtual Product Product { get; set; } = null!;
        public virtual RawMaterial RawMaterial { get; set; } = null!;
    }
}