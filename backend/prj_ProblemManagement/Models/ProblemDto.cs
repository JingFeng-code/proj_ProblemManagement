namespace prj_ProblemManagement.Models
{
    public class ProblemDto
    {
        public string ProblemId { get; set; } = default!;
        public string Source { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public string? EquipmentId { get; set; }
        public string? Severity { get; set; }
        public string Status { get; set; } = default!;
        public string? CreatedBy { get; set; }
        public string LocationId { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
