using System.ComponentModel.DataAnnotations;

namespace MOM_1.Models
{
    public class MOM_Meetings
    {
        [Key]
        public int MeetingID { get; set; }

        [Required(ErrorMessage = "Please select meeting date")]
        [DataType(DataType.Date)]
        [Display(Name = "Meeting Date")]
        public DateTime MeetingDate { get; set; }

        [Required(ErrorMessage = "Please select meeting venue")]
        [Display(Name = "Venue")]
        public int MeetingVenueID { get; set; }

        [Required(ErrorMessage = "Please select meeting type")]
        [Display(Name = "Meeting Type")]
        public int MeetingTypeID { get; set; }

        [Required(ErrorMessage = "Please select department")]
        [Display(Name = "Department")]
        public int DepartmentID { get; set; }

        [StringLength(250, ErrorMessage = "Description cannot exceed 250 characters")]
        [Display(Name = "Description")]
        public string? MeetingDescription { get; set; }

        [StringLength(250)]
        [Display(Name = "Document Path")]
        public string? DocumentPath { get; set; }

        [Display(Name = "Created On")]
        public DateTime Created { get; set; } = DateTime.Now;

        [Display(Name = "Modified On")]
        public DateTime Modified { get; set; } = DateTime.Now;

        [Display(Name = "Is Cancelled")]
        public bool? IsCancelled { get; set; } = false;

        [DataType(DataType.Date)]
        [Display(Name = "Cancellation Date")]
        public DateTime? CancellationDateTime { get; set; }

        [StringLength(250)]
        [Display(Name = "Cancellation Reason")]
        public string? CancellationReason { get; set; }

        public string? MeetingVenueName { get; set; }
        public string? MeetingTypeName { get; set; }
        public string? DepartmentName { get; set; }
    }
}