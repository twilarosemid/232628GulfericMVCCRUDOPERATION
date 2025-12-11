using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _232628GulfericMVCCRUDOPERATION.Models
{
    [Table("232628GulfericUSER")]
    public class _232628GulfericUSERMODEL
    {
        [Key]
        public int USERID { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "First Name")]
        public string FNAME { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Last Name")]
        public string LNAME { get; set; }

        [StringLength(100)]
        [Display(Name = "Middle Name")]
        public string MNAME { get; set; }

        [Required]
        [StringLength(255)]
        [DataType(DataType.Password)]
        public string PASSWORD { get; set; }
    }
}