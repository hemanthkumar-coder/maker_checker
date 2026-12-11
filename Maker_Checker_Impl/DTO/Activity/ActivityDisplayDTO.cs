namespace Maker_Checker_Impl.DTO.Activity
{
    public class ActivityDisplayDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? ParentId { get; set; }
        public bool IsEnabled { get; set; }

        public IEnumerable<ActivityDisplayDTO> ChildActivities { get; set; } = new List<ActivityDisplayDTO>();
    }
}
