using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lagen.DAL.Models
{
    public class TaskComment
    {
        public int Id { get; set; }

        public int TaskedId { get; set; }

        public int EmployeeId { get; set; }

        public string Comments { get; set; }

        public DateTime DateCreated { get; set; }
    }
}
