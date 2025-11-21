using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTAVSDC.models.vsdc
{
    public class Purchase
    {
        public string Tpin { get; set; }
        public string BhfId { get; set; }
        public string SpplrTpin { get; set; }
        public string SpplrBhfId { get; set; }
        public string PchsTyCd { get; set; }
        public string PchsSttsCd { get; set; }
        public string PchsDt { get; set; }
        public int TotItemCnt { get; set; }
        public decimal TotTaxblAmt { get; set; }
        public decimal TotTaxAmt { get; set; }
        public decimal TotAmt { get; set; }
        public string Remark { get; set; }
        public string RegrId { get; set; }
        public string RegrNm { get; set; }
        public string ModrId { get; set; }
        public string ModrNm { get; set; }
        public List<PurchaseItem> ItemList { get; set; }
    }

    

}
