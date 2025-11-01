using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Lagen.DAL.Models
{
    public class Employee
    {


        public int EmployeeId { get; set; }


        [Required(ErrorMessage ="أسم الموظف مطلوب")]
        [StringLength(100)]
        public string fullName { get; set; }


        [Required(ErrorMessage ="المسمي الوظيفي مطلوب ")]
        public string jobtitle { get; set; }

    }
}
