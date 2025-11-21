using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTAVSDC.models.vsdc
{

    public class SalesItem
    {
        public int ItemSeq { get; set; }
        public string ItemCd { get; set; }
        public string ItemClsCd { get; set; }
        public string ItemNm { get; set; }
        public string PkgUnitCd { get; set; }
        public decimal Pkg { get; set; }
        public string QtyUnitCd { get; set; }
        public decimal Qty { get; set; }
        public decimal Prc { get; set; }
        public decimal SplyAmt { get; set; }
        public decimal VatTaxblAmt { get; set; }
        public decimal VatAmt { get; set; }
        public decimal TotAmt { get; set; }
    }
}
