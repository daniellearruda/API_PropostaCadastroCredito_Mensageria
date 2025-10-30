namespace Shared.Contracts;

// Evento publicado quando um cliente é criado
public record ClientCreated(Guid ClientId, string Name, string Cpf, DateTimeOffset CreatedAt);

// Evento publicado quando uma proposta é pontuada
public record ProposalScored(Guid ProposalId, Guid ClientId, int Score, ProposalDecision Decision, DateTimeOffset ScoredAt);

// Enum de decisão com base no score
public enum ProposalDecision
{
    Denied = 0,
    SingleCard = 1,
    UpToTwoCards = 2
}

// Evento publicado quando um cartão é emitido
public record CardIssued(Guid CardId, Guid ClientId, string CardNumberMask, decimal Limit);

// Evento publicado quando falha a emissão de cartão
public record CardIssueFailed(Guid ClientId, string Reason);
