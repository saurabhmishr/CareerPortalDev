namespace JobPortalDev.Models
{
    public class JobApplication
    {
        public int Id { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int JobId { get; set; }
    }
}
