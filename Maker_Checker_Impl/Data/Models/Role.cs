namespace Maker_Checker_Impl.Data.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<RoleActivity> RoleActivities { get; set; } = new List<RoleActivity>();
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
