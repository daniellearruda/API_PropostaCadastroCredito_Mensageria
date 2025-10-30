namespace ProposalService.Data;

public class Proposal
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public int Score { get; set; }
    public int Decision { get; set; }
    public DateTime CreatedAt { get; set; }
}
