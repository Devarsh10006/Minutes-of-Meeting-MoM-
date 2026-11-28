using System.ComponentModel.DataAnnotations;

namespace MOM_1.Models
{
    public class MOM_MeetingType
    {
        [Key]
        public int MeetingTypeID { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Meeting type Name cannot exceed 100 characters")]
        public string? MeetingTypeName { get; set; }

        [StringLength(100, ErrorMessage = "Remarks cannot exceed 100 characters")]
        public string? Remarks { get; set; }

        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Created { get; set; } = DateTime.Now;

        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Modified { get; set; } = DateTime.Now;
    }
}
