using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _232628GulfericMVCCRUDOPERATION.Models
{
    [Table("232628GulfericSTUDENT")]
    public class _232628GulfericSTUDENTMODEL
    {
        [Key]
        public int STUDENTID { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [StringLength(100)]
        [Display(Name = "First Name")]
        public string FNAME { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(100)]
        [Display(Name = "Last Name")]
        public string LNAME { get; set; }

        [StringLength(100)]
        [Display(Name = "Middle Name")]
        public string MNAME { get; set; }

        [Required(ErrorMessage = "Birthday is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Birthday")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime BDAY { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [StringLength(10)]
        [Display(Name = "Gender")]
        public string GENDER { get; set; }

        [Display(Name = "Course")]
        [ForeignKey("Course")]
        public int? COURSEID { get; set; }

        public virtual _232628GulfericCOURSEMODEL Course { get; set; }
    }
}