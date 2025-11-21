using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTAVSDC.models.vsdc
{
    public class StandardCodeClass
    {
        [StringLength(2)]
        public string cdCls { get; set; }
        [StringLength(60)]
        public string cdClsNm { get; set; }
        public DateTime createdAt { get; set; } = DateTime.Now;
        public DateTime updatedAt { get; set; } = DateTime.Now;
        public int createdBy { get; set; }
        public int updatedBy { get; set; }

        public List<StandardCode> StandardCodes { get; set; }
    }
   
}
