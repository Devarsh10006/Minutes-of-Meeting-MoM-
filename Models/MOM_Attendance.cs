using System;
using System.ComponentModel.DataAnnotations;

namespace MOM_1.Models
{
    public class MOM_Attendance
    {
        [Key]
        public int MeetingMemberID { get; set; }

        [Required]
        public DateTime MeetingDate { get; set; }

        [Required]
        [StringLength(100)]
        public string MeetingTypeName { get; set; }

        [Required]
        [StringLength(100)]
        public string MeetingVenueName { get; set; }

        [Required]
        [StringLength(100)]
        public string DepartmentName { get; set; }

        [Required]
        [StringLength(100)]
        public string StaffName { get; set; }

        [Required]
        [EmailAddress]
        public string StaffEmail { get; set; }

        [Required]
        public bool IsPresent { get; set; }

        [StringLength(250)]
        public string? Remarks { get; set; }
    }
}