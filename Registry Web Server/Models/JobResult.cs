namespace Registry_Web_Server.Models
{
    public class JobResult
    {
        public int Id { get; set; }
        public string JobId { get; set; }
        public string FromClientId { get; set; } 
        public string OwnerClientId { get; set; }
        public string ResultBase64 { get; set; } 
        public string ResultText { get; set; }
        public DateTime SubmittedAtUtc { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
    }

}
