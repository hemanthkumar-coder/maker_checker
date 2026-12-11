namespace Maker_Checker_Impl.Data.Models
{
    public class Activity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? ParentId { get; set; }
        public Activity? Parent { get; set; }
        public ICollection<Activity> Children { get; set; } = new List<Activity>();
        public ICollection<RoleActivity> RoleActivities { get; set; } = new List<RoleActivity>();
    }
}
