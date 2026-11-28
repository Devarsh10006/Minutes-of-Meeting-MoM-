using System.ComponentModel.DataAnnotations;

namespace MOM_1.Models
{
    public class MOM_MeetingMember
    {
        [Key]
        public int MeetingMemberID { get; set; }

        public int MeetingID { get; set; }

        public int StaffID { get; set; }

        public bool IsPresent { get; set; }

        [StringLength(100, ErrorMessage = "Remarks cannot exceed 100 characters")]
        public string? Remarks { get; set; }

        public DateTime Created { get; set; } = DateTime.Now;

        public DateTime Modified { get; set; } = DateTime.Now;

        public DateTime MeetingDate { get; set; }
        public string? StaffName { get; set; }
        public string? DepartmentName { get; set; }
    }
}
