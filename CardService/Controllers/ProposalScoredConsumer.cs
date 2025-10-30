using CardService.Data;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts;

namespace CardService.Consumers;

public class ProposalScoredConsumer : IConsumer<ProposalScored>
{
    private readonly CardDbContext _db;
    private readonly IPublishEndpoint _publish;

    public ProposalScoredConsumer(CardDbContext db, IPublishEndpoint publish)
    {
        _db = db;
        _publish = publish;
    }

    public async Task Consume(ConsumeContext<ProposalScored> context)
    {
        var msg = context.Message;

        // Evita processar a mesma proposta duas vezes
        if (await _db.Cards.AnyAsync(c => c.ProposalId == msg.ProposalId))
            return;

        var cardsToIssue = msg.Decision switch
        {
            ProposalDecision.Denied => 0,
            ProposalDecision.SingleCard => 1,
            ProposalDecision.UpToTwoCards => 2,
            _ => 0
        };

        for (int i = 0; i < cardsToIssue; i++)
        {
            var card = new Card
            {
                Id = Guid.NewGuid(),
                ClientId = msg.ClientId,
                ProposalId = msg.ProposalId,
                Limit = cardsToIssue == 1 ? 1000m : 5000m,
                CreatedAt = DateTime.UtcNow,
                Mask = "XXXX-XXXX-XXXX-" + new Random().Next(1000, 9999)
            };

            _db.Cards.Add(card);
            await _publish.Publish(new CardIssued(card.Id, card.ClientId, card.Mask, card.Limit));
        }

        await _db.SaveChangesAsync();
    }
}
