namespace Maker_Checker_Impl.DTO.RoleActivity
{
    public class RoleActivityDetails
    {
        public int RoleId { get; set; }
        public int ActivityId { get; set; }
        public int? ParentId { get; set; }
        public bool IsEnabled { get; set; }
    }
}
