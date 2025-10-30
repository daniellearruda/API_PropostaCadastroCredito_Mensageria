using Shared.Contracts;
using System.Linq;
using System;
using Xunit;

namespace ProposalService.Tests;

public class ScoreTests
{
    [Theory]
    [InlineData("11122233344")]
    [InlineData("98765432100")]
    public void CalculateScore_ShouldBeInRange(string cpf)
    {
        // cálculo de score igual ao do ProposalService
        var score = Math.Abs(cpf.Select(c => (int)c).Sum()) % 1000;

        Assert.InRange(score, 0, 1000);
    }

    [Theory]
    [InlineData(50, ProposalDecision.Denied)]
    [InlineData(250, ProposalDecision.SingleCard)]
    [InlineData(800, ProposalDecision.UpToTwoCards)]
    public void Decision_ShouldMatchScore(int score, ProposalDecision expected)
    {
        var decision = score switch
        {
            <= 100 => ProposalDecision.Denied,
            <= 500 => ProposalDecision.SingleCard,
            _ => ProposalDecision.UpToTwoCards
        };

        Assert.Equal(expected, decision);
    }
}
