namespace Claims.Api.Models;

public class Claim
{
    public int Id { get; set; }

    public string ClaimNumber { get; set; } = string.Empty;

    public string PolicyholderName { get; set; } = string.Empty;

    public string ClaimType { get; set; } = string.Empty;

    public DateTime DateSubmitted { get; set; } = DateTime.UtcNow;

    public decimal Amount { get; set; }

    public string Status { get; set; } = "Pending Review";

    public string Description { get; set; } = string.Empty;

    public string AssignedAdjuster { get; set; } = string.Empty;

    public string RepairerName { get; set; } = string.Empty;
}