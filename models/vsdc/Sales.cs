using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTAVSDC.models.vsdc
{
    public class Sales
    {
        public string Tpin { get; set; }
        public string BhfId { get; set; }
        public string CisInvcNo { get; set; }
        public string CustTpin { get; set; }
        public string CustNm { get; set; }
        public string SalesTyCd { get; set; }
        public string RcptTyCd { get; set; }
        public string PmtTyCd { get; set; }
        public string SalesSttsCd { get; set; }
        public string CfmDt { get; set; }
        public string SalesDt { get; set; }
        public int TotItemCnt { get; set; }
        public decimal TaxblAmtA { get; set; }
        public decimal TotTaxblAmt { get; set; }
        public decimal TotTaxAmt { get; set; }
        public decimal TotAmt { get; set; }
        public string PrchrAcptcYn { get; set; }
        public string Remark { get; set; }
        public string RegrId { get; set; }
        public string RegrNm { get; set; }
        public string ModrId { get; set; }
        public string ModrNm { get; set; }
        public List<SalesItem> ItemList { get; set; }
    }


}
