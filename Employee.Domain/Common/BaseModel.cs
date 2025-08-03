using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Domain.Common
{
    public class BaseModel
    {
        [Key]
        public Guid EmplyeeID { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime ModifitedOn { get; set; }
        public string ModifitedBy { get; set; }

    }
}
