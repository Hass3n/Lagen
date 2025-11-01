using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lagen.Models;

namespace Lagen.DAL.Models
{
    public class Committee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CommitteeId { get; set; }

        [Required(ErrorMessage ="أسم اللجنة مطلوب")]
        [StringLength(100)]

        public string Name { get; set; }

        public bool Istemparry { get; set; }


        [Required(ErrorMessage ="غرض اللجنة مطلوب")]
        [StringLength(200)]

        public string Purpose { get; set; }

        [Required(ErrorMessage ="تفاصيل اللجنة مطلوبة")]
        public string Descrptions { get; set; }

        [Required(ErrorMessage ="تاريخ البداية مطلوب")]
        [DataType(DataType.Date)]
        public DateTime startDate { get; set; }


        [Required(ErrorMessage ="تاريخ النهاية مطلوبة")]
        [DataType(DataType.Date)]
        public DateTime endData { get; set; }




        public virtual ICollection<CommitteeParticipant> Participants { get; set; }=new HashSet<CommitteeParticipant>();
        public virtual ICollection<CommitteeFile> Files { get; set; } = new HashSet<CommitteeFile>();


        
        


    }
}
