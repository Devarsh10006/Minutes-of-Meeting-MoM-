using System;
using System.ComponentModel.DataAnnotations;

namespace MOM_1.Models
{
    public class MOM_MeetingVenue
    {
        [Key]
        public int MeetingVenueID { get; set; }

        [Required(ErrorMessage = "Venue Name is required")]
        [StringLength(100, ErrorMessage = "Venue Name cannot exceed 100 characters")]
        public string? MeetingVenueName { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Created { get; set; } = DateTime.Now;

        [DataType(DataType.DateTime)]
        public DateTime Modified { get; set; } = DateTime.Now;
    }
}
