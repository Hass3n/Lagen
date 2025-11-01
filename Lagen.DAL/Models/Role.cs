using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lagen.DAL.Models
{
    public class Role
    {

        public int RoleId { get; set; }

        [Required(ErrorMessage ="أسم الدور مطلوب")]
        public string RoleName { get; set; }
    }
}
