using System.ComponentModel.DataAnnotations;

namespace Maker_Checker_Impl.DTO.User
{
    public class UserAddRequest
    {
        [Required(ErrorMessage = "Name is Required")]
        public required string Name { get; set; }
        [Required(ErrorMessage = "Email is Required")]
        public required string Email { get; set; }
        [Required(ErrorMessage = "Role Id is Required")]
        public int RoleId { get; set; }
    }
}
