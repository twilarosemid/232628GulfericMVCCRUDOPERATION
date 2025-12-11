using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _232628GulfericMVCCRUDOPERATION.Models
{
    [Table("232628GulfericCOURSE")]
    public class _232628GulfericCOURSEMODEL
    {
        [Key]
        public int COURSEID { get; set; }

        [Required(ErrorMessage = "Course code is required")]
        [StringLength(20)]
        [Display(Name = "Course Code")]
        // Assuming COURSECODE is part of the model based on your DDL
        public string COURSECODE { get; set; }

        [Required(ErrorMessage = "Course description is required")]
        [StringLength(200)]
        [Display(Name = "Course Description")]
        public string DESCRIPTION { get; set; }
    }
}