using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace MTAVSDC.models.vsdc
{
    internal class VsdcDevice
    {
        [StringLength(3)]
        public string ResultCd { get; set; }

        [StringLength(2000)]
        public string ResultMsg { get; set; }

        [StringLength(14)]
        public string ResultDt { get; set; }

        [StringLength(10)]
        public string Tpin { get; set; }

        [StringLength(255)]
        public string TaxprNm { get; set; }

        [StringLength(100)]
        public string BsnsActv { get; set; }

        [StringLength(3)]
        public string BhfId { get; set; }

        [StringLength(60)]
        public string BhfNm { get; set; }

        [StringLength(8)]
        public string BhfOpenDt { get; set; }

        [StringLength(100)]
        public string PrvncNm { get; set; }

        [StringLength(100)]
        public string DstrtNm { get; set; }

        [StringLength(100)]
        public string SctrNm { get; set; }

        [StringLength(100)]
        public string LocDesc { get; set; }

        [StringLength(1)]
        public string HqYn { get; set; }

        [StringLength(60)]
        public string MgrNm { get; set; }

        [StringLength(20)]
        public string MgrTelNo { get; set; }

        [StringLength(50)]
        public string MgrEmail { get; set; }

        [StringLength(12)]
        public string SdicId { get; set; }

        [StringLength(11)]
        public string MrcNo { get; set; }

        public long LastSaleInvcNo { get; set; }
        public long LastPchsInvcNo { get; set; }
        public long LastSaleRcptNo { get; set; }
        public long LastInvcNo { get; set; }
        public long LastTrainInvcNo { get; set; }
        public long LastProfrmInvcNo { get; set; }
        public long LastCopyInvcNo { get; set; }
    }
}
