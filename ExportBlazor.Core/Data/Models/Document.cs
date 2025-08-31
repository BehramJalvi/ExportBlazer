using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExportBlazer.Data.Models
{
    // Document Entity for attachments
    public class Document : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string FileName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? FileType { get; set; }

        public long FileSize { get; set; }

        [MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? DocumentType { get; set; } // Invoice, PO, PackingList, BillOfLading, etc.

        public int? OrderId { get; set; }
        public int? InvoiceId { get; set; }
        public int? PurchaseOrderId { get; set; }

        // Navigation Properties
        public virtual Order? Order { get; set; }
        public virtual Invoice? Invoice { get; set; }
        public virtual PurchaseOrder? PurchaseOrder { get; set; }
    }
}