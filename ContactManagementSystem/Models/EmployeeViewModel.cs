using System.ComponentModel.DataAnnotations;

namespace ContactManagementSystem.Models
{
    public class EmployeeViewModel
    {
        public int EmpID { get; set; }

        [Display(Name = "Name")]
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, ErrorMessage = "Name can be 50 characters at most.")]
        public string EmpName { get; set; }

        [Display(Name = "Address")]
        [Required(ErrorMessage = "Address is required.")]
        [StringLength(50, ErrorMessage = "Address can be 50 characters at most.")]
        public string EmpAddress { get; set; }

        [Display(Name = "Contact number")]
        [Required(ErrorMessage = "Contact number is required.")]
        [StringLength(50, ErrorMessage = "Contact number can be 50 characters at most.")]
        public string EmpContact { get; set; }

        [Display(Name = "Department")]
        [Required(ErrorMessage = "Department is required.")]
        public int? DepartmentID { get; set; }

        /// <summary>The picture as a data address: "data:image/jpeg;base64,...".</summary>
        [Display(Name = "Picture")]
        [StringLength(3500000, ErrorMessage = "The picture can be 2.5 MB at most.")]
        [RegularExpression(@"data:image/(jpeg|png);base64,[A-Za-z0-9+/]+={0,2}", ErrorMessage = "The picture must be a JPEG or PNG file.")]
        public string EmpImage { get; set; }

        public string DepartmentName { get; set; }
    }
}
