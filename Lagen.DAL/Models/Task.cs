using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lagen.DAL.Models
{
    public class Tasks
    {

        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public int CreatedById { get; set; }


        public DateTime DueDate { get; set; }

        public string Status { get; set; }

        public DateTime? CompleteDate { get; set; }

        public virtual ICollection<TaskAssignment> AssignedUsers { get; set; }=new HashSet<TaskAssignment>();
        public virtual ICollection<TaskComment> Comments { get; set; } = new HashSet<TaskComment>();

        
    }
}
