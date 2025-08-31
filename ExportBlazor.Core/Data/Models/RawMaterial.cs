using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExportBlazer.Data.Models
{
    // RawMaterial Entity
    public class RawMaterial : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(50)]
        public string? MaterialCode { get; set; }

        [Required]
        [MaxLength(20)]
        public string Unit { get; set; } = "KG";

        [Required]
        [Column(TypeName = "decimal(18,4)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal StockQuantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MinimumStockLevel { get; set; }

        public int? PreferredSupplierId { get; set; }

        // Navigation Properties
        public virtual Supplier? PreferredSupplier { get; set; }
        public virtual ICollection<ProductRawMaterial> ProductRawMaterials { get; set; } = new List<ProductRawMaterial>();
        public virtual ICollection<PurchaseOrderItem> PurchaseOrderItems { get; set; } = new List<PurchaseOrderItem>();
    }
}