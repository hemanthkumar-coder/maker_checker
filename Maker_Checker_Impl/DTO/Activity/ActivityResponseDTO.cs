namespace Maker_Checker_Impl.DTO.Activity
{
    public class ActivityResponseDTO
    {
        public int ActivityId { get; set; }
        public string ActivityName { get; set; } = string.Empty;
        public int? ParentActivityId { get; set; }
        public string ParentActivityName { get; set; } = string.Empty;
        public List<ActivityResponseDTO> Children { get; set; } = new List<ActivityResponseDTO>();
    }
}
