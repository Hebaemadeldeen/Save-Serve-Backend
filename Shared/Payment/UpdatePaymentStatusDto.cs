namespace Shared.Payment
{
    public record UpdatePaymentStatusDto
    {
        public string Status { get; init; } = string.Empty; // Pending / Completed / Failed
    }
}
