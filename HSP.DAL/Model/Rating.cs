using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HSP.DAL.Model
{
    public  class Rating
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

   
        public int Score { get; set; }

    
        public string Comment { get; set; }


      
        public Guid RequestId { get; set; }
        [ForeignKey("RequestId")]
        public Request Request { get; set; }
    }
}
