namespace Maker_Checker_Impl.DTO.RoleActivity
{
    public class GetRoleActivityDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? ParentId { get; set; }
    }
}
