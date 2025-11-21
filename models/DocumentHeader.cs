using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MTAVSDC.Models
{
    /// <summary>
    /// Represents a document header for a transaction.
    /// </summary>
    public class DocumentHeader
    {
        // Primary key
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // Document Type
        public int DocumentType { get; set; }

        // Document Number
        [StringLength(8)]
        public string DocumentNumber { get; set; }

        // Customer/Supplier Code
        [StringLength(6)]
        public string CustomerCode { get; set; }

        // Document Date
        public DateTime Date { get; set; }

        // Order Number
        [StringLength(25)]
        public string OrderNumber { get; set; }

        // Salesman Code
        [StringLength(5)]
        public string SalesmanCode { get; set; }

        // User ID
        public int UserID { get; set; }

        // Inclusive/Exclusive Document
        [StringLength(1)]
        public string Exclusive { get; set; }

        // Document Messages
        [StringLength(30)]
        public string Message1 { get; set; }

        [StringLength(30)]
        public string Message2 { get; set; }

        [StringLength(30)]
        public string Message3 { get; set; }

        // Delivery Addresses
        [StringLength(30)]
        public string DeliveryAddress1 { get; set; }

        [StringLength(30)]
        public string DeliveryAddress2 { get; set; }

        [StringLength(30)]
        public string DeliveryAddress3 { get; set; }

        [StringLength(30)]
        public string DeliveryAddress4 { get; set; }

        [StringLength(30)]
        public string DeliveryAddress5 { get; set; }

        // Settlement Terms Code
        public int Terms { get; set; }

        // Extra Costs Invoice
        [StringLength(1)]
        public string ExtraCosts { get; set; }

        // Cost Code
        [StringLength(5)]
        public string CostCode { get; set; }

        // Document Period
        public int Period { get; set; }

        // Invoice Due Date / Quote Closing Date
        public DateTime QuoteClosingDate { get; set; }

        // Telephone Number
        [StringLength(16)]
        public string Telephone { get; set; }

        // Fax Number
        [StringLength(16)]
        public string Fax { get; set; }

        // Contact Name
        [StringLength(16)]
        public string Contact { get; set; }

        // Foreign Currency Code
        public int CurrencyCode { get; set; }

        // Exchange Rate
        public double ExchangeRate { get; set; }

        // Document Discount Percentage
        public double DiscountPercent { get; set; }

        // Total Value in Home Currency
        public double Total { get; set; }

        // Home / Foreign Currency Total
        public double FCurrTotal { get; set; }

        // Total Tax in Home Currency
        public double TotalTax { get; set; }

        // Home / Foreign Currency Total Tax
        public double FCurrTotalTax { get; set; }

        // Total Cost
        public double TotalCost { get; set; }

        // Invoice Deleted
        [StringLength(1)]
        public string InvoiceDeleted { get; set; }

        // Invoice Print Status
        [StringLength(1)]
        public string InvoicePrintStatus { get; set; }

        // On Hold
        [StringLength(1)]
        public string Onhold { get; set; }

        // GRNMisc
        [StringLength(1)]
        public string GRNMisc { get; set; }

        // Paid
        [StringLength(1)]
        public string Paid { get; set; }

        // Freight
        [StringLength(10)]
        public string Freight { get; set; }

        // Ship
        [StringLength(16)]
        public string Ship { get; set; }

        // Is TMB Document
        [StringLength(1)]
        public string IsTMBDoc { get; set; }

        // Email
        [StringLength(20)]
        public string Email { get; set; }

        // Exported
        [StringLength(1)]
        public string Exported { get; set; }

        // Export Reference
        [StringLength(4)]
        public string ExportRef { get; set; }

        // Export Number
        public int ExportNum { get; set; }

        // Email Flag
        [StringLength(1)]
        public string EmailFlag { get; set; }
    }
}
