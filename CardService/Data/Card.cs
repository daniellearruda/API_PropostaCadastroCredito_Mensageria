namespace CardService.Data;

public class Card
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid ProposalId { get; set; }
    public string Mask { get; set; } = string.Empty;
    public decimal Limit { get; set; }
    public DateTime CreatedAt { get; set; }
}
