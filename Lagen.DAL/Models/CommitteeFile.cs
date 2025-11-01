using Lagen.DAL.Models;

namespace Lagen.Models
{
    public class CommitteeFile
    {

        public int Id { get; set; }
        public int CommitteeId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public DateTime UploadDate { get; set; }

        public Committee Committee { get; set; }
    }
}
