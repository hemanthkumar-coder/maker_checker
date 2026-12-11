namespace Maker_Checker_Impl.Data.Models
{
    public class RoleActivity
    {
        public int RoleId { get; set; }
        public int ActivityId { get; set; }
        public Role Role { get; set; } = null!;
        public Activity Activity { get; set; } = null!;
        public bool IsEnabled { get; set; } = false;
    }
}
