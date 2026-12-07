namespace IncidentApi.Domain
{
    public class Attachment
    {
        public int Id { get; set; }
        public int IncidentId { get; set; }
        public required string FileName { get; set; }
        public required string ContentType { get; set; }
        public long SizeBytes { get; set; }
        public required string StorageKey { get; set; }
        public DateTimeOffset UploadedAt { get; set; }
    }
}
