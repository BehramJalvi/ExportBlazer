using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExportBlazer.Data.Models
{
    // Currency Entity for exchange rates
    public class Currency : BaseEntity
    {
        [Required]
        [MaxLength(3)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(10)]
        public string Symbol { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,6)")]
        public decimal ExchangeRate { get; set; } // Rate to base currency

        public DateTime LastUpdated { get; set; }
    }
}