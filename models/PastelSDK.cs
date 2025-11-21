using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Runtime.InteropServices;
using MTAVSDC.Models;

namespace MTAVSDC
{
    public class PastelSDK
    {
        [DllImport("PastelSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern string DefineDocumentHeader(string data);

        public string DefineDocumentHeader(DocumentHeader header)
        {
            string data = $"{header.DocumentType}|{header.DocumentNumber}|{header.CustomerCode}|{header.Date:dd/MM/yyyy}|{header.OrderNumber}|{header.SalesmanCode}|{header.UserID}|{header.Exclusive}|{header.Message1}|{header.Message2}|{header.Message3}|{header.DeliveryAddress1}|{header.DeliveryAddress2}|{header.DeliveryAddress3}|{header.DeliveryAddress4}|{header.DeliveryAddress5}|{header.Terms}|{header.ExtraCosts}|{header.CostCode}|{header.Period}|{header.QuoteClosingDate:dd/MM/yyyy}|{header.Telephone}|{header.Fax}|{header.Contact}|{header.CurrencyCode}|{header.ExchangeRate}|{header.DiscountPercent}|{header.Total}|{header.FCurrTotal}|{header.TotalTax}|{header.FCurrTotalTax}|{header.TotalCost}|{header.InvoiceDeleted}|{header.InvoicePrintStatus}|{header.Onhold}|{header.GRNMisc}|{header.Paid}|{header.Freight}|{header.Ship}|{header.IsTMBDoc}|{header.Email}|{header.Exported}|{header.ExportRef}|{header.ExportNum}|{header.EmailFlag}";

            return DefineDocumentHeader(data);
        }

    }
}
