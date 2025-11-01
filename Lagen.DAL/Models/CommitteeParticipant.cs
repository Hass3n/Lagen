using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lagen.DAL.Models
{
    public class CommitteeParticipant
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // مهم جدًا

        public int Id { get; set; }

        [Required]
        public int CommitteeId { get; set; }  // Fk

        [Required (ErrorMessage ="الموظف مطلوب")]
        public int EmployeeId { get; set; }  // fk



        [Required (ErrorMessage ="الدور مطلوب")]
        public int RoleId { get; set; }   // fk



        public virtual Committee Committe { get; set; }


        public virtual Employee Employee { get; set; }


        public virtual Role Role { get; set; }

    }
}
