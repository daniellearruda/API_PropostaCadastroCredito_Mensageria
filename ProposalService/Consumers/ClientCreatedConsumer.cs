using MassTransit;
using Microsoft.EntityFrameworkCore;
using ProposalService.Data;
using Shared.Contracts;

namespace ProposalService.Consumers;

public class ClientCreatedConsumer : IConsumer<ClientCreated>
{
    private readonly ProposalDbContext _db;
    private readonly IPublishEndpoint _publish;

    public ClientCreatedConsumer(ProposalDbContext db, IPublishEndpoint publish)
    {
        _db = db;
        _publish = publish;
    }

    public async Task Consume(ConsumeContext<ClientCreated> context)
    {
        var msg = context.Message;

        // Evita processar cliente duplicado
        if (await _db.Proposals.AnyAsync(p => p.ClientId == msg.ClientId))
            return;

        // Regra simples de score
        int score = Math.Abs(msg.Cpf.Select(c => (int)c).Sum()) % 1000;

        var decision = score switch
        {
            <= 100 => ProposalDecision.Denied,
            <= 500 => ProposalDecision.SingleCard,
            _ => ProposalDecision.UpToTwoCards
        };

        var proposal = new Proposal
        {
            Id = Guid.NewGuid(),
            ClientId = msg.ClientId,
            Score = score,
            Decision = (int)decision,
            CreatedAt = DateTime.UtcNow
        };

        _db.Proposals.Add(proposal);
        await _db.SaveChangesAsync();

        await _publish.Publish(new ProposalScored(proposal.Id, proposal.ClientId, score, decision, DateTimeOffset.UtcNow));
    }
}
