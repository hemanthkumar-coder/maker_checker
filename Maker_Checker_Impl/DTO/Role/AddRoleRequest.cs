using System.ComponentModel.DataAnnotations;

namespace Maker_Checker_Impl.DTO.Role
{
    public class AddRoleRequest
    {
        [Required(ErrorMessage ="Role Name is Required")]
        public required string Name { get; set; }
        [Required(ErrorMessage ="Please Select Atleast one Activity")]
        public List<int> ActivityIds { get; set; } = new List<int>();
    }
}
