using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExportBlazer.Data.Models
{
    // Order Entity
    public class Order : BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string Reference { get; set; } = string.Empty;

        [Required]
        public DateTime OrderDate { get; set; }

        public DateTime? ShipmentDate { get; set; }
        public DateTime? DeliveryDate { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Draft"; // Draft, Confirmed, Processing, Shipped, Delivered, Cancelled

        [Required]
        public int CustomerId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ShippingCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [MaxLength(3)]
        public string CurrencyCode { get; set; } = "USD";

        [Column(TypeName = "decimal(10,6)")]
        public decimal ExchangeRate { get; set; } = 1;

        [MaxLength(500)]
        public string? ShippingAddress { get; set; }

        [MaxLength(100)]
        public string? ShippingMethod { get; set; }

        [MaxLength(100)]
        public string? PaymentTerms { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        // Navigation Properties
        public virtual Customer Customer { get; set; } = null!;
        public virtual ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        public virtual Invoice? Invoice { get; set; }
    }
}