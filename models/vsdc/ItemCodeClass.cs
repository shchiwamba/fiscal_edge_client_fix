using System;
using System.ComponentModel.DataAnnotations;

namespace MTAVSDC.models.vsdc
{
    public class ItemCodeClass
    {
        [StringLength(10)]
        public string ItemClsCd { get; set; }

        [StringLength(200)]
        public string ItemClsNm { get; set; }

        public int ItemClsLvl { get; set; }

        [StringLength(5)]
        public string TaxTyCd { get; set; }

        [StringLength(1)]
        public string MjrTgYn { get; set; }

        [StringLength(1)]
        public string UseYn { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }
}
