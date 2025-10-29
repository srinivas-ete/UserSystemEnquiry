using System.ComponentModel.DataAnnotations;

namespace PresentationLayer.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="The FirstName field is required.")]
        [StringLength(35,ErrorMessage ="Length should be less than 35.")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "The LastName field is required.")]
        [StringLength(35,ErrorMessage ="Length should be less than 35.")]
        public string LastName { get; set; }
        [Required(ErrorMessage ="The Emailid field is required.")]
        [EmailAddress(ErrorMessage ="Length should be less than 50.")]
        public string EmailId { get; set; }
        [Required(ErrorMessage ="The Max_Budget filed is required.")]
        public string Max_Budget { get; set; }
        [Required(ErrorMessage ="The phone number field is required.")]
        [Phone(ErrorMessage ="Please Enter valid phone number.")]
        [StringLength(10)]
        [RegularExpression(@"^\+?[0-9]{10}$",ErrorMessage ="Phone number should be digits only.")]
        public string Phone { get; set; }
        [Required(ErrorMessage ="The Location field is required.")]
        public string Location { get; set; }
        [Required(ErrorMessage ="The Property_Type field is required.")]
        public string Property_type { get; set; }

    }
}
