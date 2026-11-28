using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;

namespace MOM_1.Models
{
    public class MOM_Staff
    {
        [Key]
        public int StaffID { get; set; }

        public int DepartmentID { get; set; }

        [Required(ErrorMessage = "Staff Name is required")]
        [StringLength(50, ErrorMessage = "Staff Name cannot exceed 50 characters")]
        public string StaffName { get; set; }

        [Required]
        [StringLength(20, ErrorMessage = "Mobile Number cannot exceed 20 digits")]
        [RegularExpression(
            @"^[0-9]{10}$",
            ErrorMessage = "Mobile Number must be exactly 10 digits"
        )]
        public string MobileNo { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Email Address cannot exceed 50 characters")]
        [RegularExpression(
            @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
            ErrorMessage = "Invalid Email Address"
        )]
        public string EmailAddress { get; set; }

        [StringLength(250, ErrorMessage = "Remarks cannot exceed 250 characters")]
        public string? Remarks { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Created { get; set; } = DateTime.Now;

        [Required]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Modified { get; set; } = DateTime.Now;

    }
}
