using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace MOM_1.Models
{
    public class MOM_Department
    {
        [Key]
        public int DepartmentID { get; set; }

        [StringLength(100, ErrorMessage = "Department Name cannot exceed 100 characters")]
        public string? DepartmentName { get; set; }

        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        //[DateTimeConstant()]
        public DateTime Created { get; set; } = DateTime.Now;

        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Modified {  get; set; } = DateTime.Now;
    }
}