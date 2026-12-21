
namespace Claims.Api.Models;

public class RepairerMessage
{
    public int Id { get; set; }

    public int ClaimId { get; set; }

    public string RepairerName { get; set; } = string.Empty;

    public string Subject { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public string Direction { get; set; } = "Outgoing";

    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}
