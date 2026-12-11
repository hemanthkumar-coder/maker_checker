namespace Maker_Checker_Impl.DTO.Activity
{
    public class ActivitiesResponseDTO
    {
        public int ActivityId { get; set; }
        public string ActivityName { get; set; } = string.Empty;
        public int? ParentActivityId { get; set; }
        public List<ActivitiesResponseDTO> ChildActivities { get; set; } = new List<ActivitiesResponseDTO>();
    }
}
