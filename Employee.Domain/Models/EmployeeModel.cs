using Employee.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Domain.Models
{
    public class EmployeeModel :BaseModel
    {
      
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required]
        [StringLength(100)]
        public string Position { get; set; }

        [Required]
        [StringLength(100)]
        public string Department { get; set; }

        public DateTime DateOfHire { get; set; }
        //public DataRow EmpId { get; set; }
        //public object EmpName { get; set; }
        //public object DeptName { get; set; }
    }

}

