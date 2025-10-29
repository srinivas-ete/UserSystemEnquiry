using System.ComponentModel.DataAnnotations;

namespace PresentationLayer.Models
{
    public class Admin
    {
        [Key]
        [Required]
        public string EmailId { get; set; }
        [Required(ErrorMessage ="Password is required.")]
        [DataType(DataType.Password)]
        [StringLength(15,ErrorMessage="Length should be less than 15.")]
        public string Password { get; set; }
    }
}
