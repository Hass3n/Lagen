using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lagen.DAL.Models
{
    public class TaskAssignment
    {

        public int Id { get; set; }

        public int TaskId { get; set; }

        public int AssignedToId { get; set; }

        public int Progress { get; set; }

        public DateTime DateAssigned { get; set; }
    }
}
