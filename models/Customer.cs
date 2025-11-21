using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace MTAVSDC.models
{
    public class Customer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [StringLength(10)]
        public string custTpin { get; set; }

        [StringLength(3)]
        public string bhfId { get; set; }

        [StringLength(15)]
        public string custNo { get; set; }



        [StringLength(100)]
        public string custNm { get; set; }

        [StringLength(200)]
        public string adrs { get; set; }

        [StringLength(50)]
        public string email { get; set; }

        [StringLength(20)]
        public string faxNo { get; set; }

        [StringLength(1)]
        public string useYn { get; set; }

        [StringLength(1000)]
        public string remark { get; set; }

        [StringLength(60)]
        public string regrNm { get; set; }

        [StringLength(20)]
        public string regrId { get; set; }

        [StringLength(60)]
        public string modrNm { get; set; }

        [StringLength(20)]
        public string modrId { get; set; }

    
        public long createdBy { get; set; }
        
        public DateTime createdAt { get; set; }
        
        public long updatedBy { get; set; }
       
        public DateTime updatedAt { get; set; }
      
    }
}
