using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExportBlazer.Data.Models
{
    // Invoice Entity
    public class Invoice : BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Required]
        public DateTime InvoiceDate { get; set; }

        public DateTime DueDate { get; set; }
        public DateTime? PaidDate { get; set; }

        [Required]
        public int OrderId { get; set; }

        public int? CustomerId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ShippingCost { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PaidAmount { get; set; }

        [MaxLength(3)]
        public string CurrencyCode { get; set; } = "USD";

        [Required]
        [Column(TypeName = "decimal(10,6)")]
        public decimal CurrencyRate { get; set; } = 1;

        [MaxLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Paid, Partial, Overdue, Cancelled

        [MaxLength(100)]
        public string? PaymentMethod { get; set; }

        [MaxLength(100)]
        public string? PaymentReference { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        // Navigation Properties
        public virtual Order Order { get; set; } = null!;
        public virtual Customer? Customer { get; set; }
        public virtual ICollection<InvoicePayment> Payments { get; set; } = new List<InvoicePayment>();
    }
}