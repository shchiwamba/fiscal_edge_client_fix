using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MTAVSDC.models
{
    public class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public Data Data { get; set; }
    }
    public class Data
    {
        public Invoice Invoice { get; set; }
        public UploadStatus UploadStatus { get; set; }
    }
   
    public class Receipt
    {
        public int CurRcptNo { get; set; }
        public int TotRcptNo { get; set; }
        public string CustTin { get; set; }
        public string CustTpin { get; set; }
        public string RcptPbctDt { get; set; }
        public int RptNo { get; set; }
        public string RcptSign { get; set; }
        public string IntrlData { get; set; }
    }

    public class Invoice
    {
        public string Tpin { get; set; }
        public string Tin { get; set; }
        public string BhfId { get; set; }
        public string CustNm { get; set; }
        public string CustTin { get; set; }
        public decimal TotAmt { get; set; }
        public string SalesDt { get; set; }
        public string CisInvcNo { get; set; }
         public string currencyTyCd { get; set; }
        public string exchangeRt { get; set; }
        public string totTaxblAmt { get; set; }
        public string  totTaxAmt { get; set; }
        public string  totAmt { get; set; }
        public string InvcNo { get; set; }
        public Receipt Receipt { get; set; } // Added Receipt details
        public List<Item> ItemList { get; set; }
    }

    public class Item
    {
        public int ItemSeq { get; set; }
        public string ItemNm { get; set; }
        public string ItemCd { get; set; }
        public int Pkg { get; set; }
        public decimal SplyAmt { get; set; }
        public decimal TotAmt { get; set; }
        public int Qty { get; set; }
        public decimal Prc { get; set; }
    }
    public class FiscalInfo
    {
        
        public int Id { get; set; }

        public string InvoiceNumber { get; set; }
        public string Message { get; set; }
    }
    public class PurchaseInfo
    {

        public int Id { get; set; }

        public string InvoiceNumber { get; set; }
        public string Message { get; set; }
    }
    public class UploadStatus
    {
        public string Status { get; set; }
        public string UploadDate { get; set; }
    }

}
