namespace IncidentApi.Domain
{
    public class Incident
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public Severity Severity { get; set; }
        public IncidentStatus Status { get; set; }
        public required string ReporterId { get; set; }
        public string? AssigneeId { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public List<Attachment> Attachments { get; set; } = new List<Attachment>();
    }
}