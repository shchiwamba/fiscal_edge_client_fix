using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTAVSDC.models
{
    public class AppConfig
    {
        public string AppUrl { get; set; }
        public string Pos { get; set; }
        public int InvoiceFrequency { get; set; }
        public bool StockSync { get; set; }
        public int StockFrequency { get; set; }
        public int PurchaseFrequency { get; set; }
        public string HDBDOTNETCORE { get; set; }
    }
}
