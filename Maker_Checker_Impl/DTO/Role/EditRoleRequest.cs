using System.ComponentModel.DataAnnotations;

namespace Maker_Checker_Impl.DTO.Role
{
    public class EditRoleRequest
    {
        [Required(ErrorMessage ="Role id is Required")]
        public int RoleId { get; set; }
        [Required(ErrorMessage = "Role Name is Required")]
        public string Name { get; set; }
        public IEnumerable<int>? ActivityIds { get; set; } = new List<int>();
    }
}
