using Maker_Checker_Impl.DTO.Activity;

namespace Maker_Checker_Impl.DTO.User
{
    public class UserDetailsDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public IEnumerable<ActivityDisplayDTO> Activities { get; set; } = new List<ActivityDisplayDTO>(); 
    }
}
