using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTAVSDC.models
{
    public class PosConfig
    {

        public string Company { get; set; }
        public string ConnectionString { get; set; }
        public string APIKey { get; set; }
        public string TerminalId { get; set; }
        public string BranchId { get; set; }
        public Dictionary<string, string> PastelTaxMapping { get; set; } 
        public bool Base64Image { get; set; }
        public int LineItemDelay { get; set; }
    }
}

