using MTAVSDC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTAVSDC
{
    public class DocumentService
    {
        public void CreateDocumentHeader()
        {
            DocumentHeader header = new DocumentHeader
            {
                DocumentType = 1,
                DocumentNumber = "12345678",
                CustomerCode = "CUST01",
                Date = DateTime.Now,
                OrderNumber = "ORD123456",
                SalesmanCode = "S001",
                UserID = 1,
                Exclusive = "0",
                Message1 = "Thank you for your business",
                Message2 = "Please contact us if you have any questions",
                Message3 = "",
                DeliveryAddress1 = "123 Main St",
                DeliveryAddress2 = "Apt 4B",
                DeliveryAddress3 = "Springfield",
                DeliveryAddress4 = "IL",
                DeliveryAddress5 = "USA",
                Terms = 30,
                ExtraCosts = "0",
                CostCode = "CC01",
                Period = 101,
                QuoteClosingDate = DateTime.Now.AddDays(30),
                Telephone = "555-1234",
                Fax = "555-5678",
                Contact = "John Doe",
                CurrencyCode = 1,
                ExchangeRate = 1.0,
                DiscountPercent = 0.0,
                Total = 1000.0,
                FCurrTotal = 1000.0,
                TotalTax = 100.0,
                FCurrTotalTax = 100.0,
                TotalCost = 900.0,
                InvoiceDeleted = "0",
                InvoicePrintStatus = "Y",
                Onhold = "0",
                GRNMisc = "0",
                Paid = "0",
                Freight = "0.0",
                Ship = "DHL",
                IsTMBDoc = "0",
                Email = "customer@example.com",
                Exported = "0",
                ExportRef = "EX01",
                ExportNum = 1,
                EmailFlag = "0"
            };

            // Assuming DefineDocumentHeader is a method that sends the document header to the SDK
            PastelSDK sdk = new PastelSDK();
            string result = sdk.DefineDocumentHeader(header);
            Console.WriteLine(result);
        }
    }
}