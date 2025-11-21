using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTAVSDC.models.vsdc
{
    public class StandardCode
    {
        [StringLength(5)]
        public string cd { get; set; }
        [StringLength(60)]
        public string cdNm { get; set; }
        [StringLength(60)]
        public string userDfnNm1 { get; set; }
        public DateTime createdAt { get; set; } = DateTime.Now;
        public DateTime updatedAt { get; set; } = DateTime.Now;
        public int createdBy { get; set; }
        public int updatedBy { get; set; }
    }
}