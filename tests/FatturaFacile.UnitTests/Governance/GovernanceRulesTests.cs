// <copyright file="GovernanceRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Governance;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Governance;

namespace FatturaFacile.UnitTests.Governance;

/// <summary>The pure rules of governance.</summary>
public sealed class GovernanceRulesTests
{
    /// <summary>Scores are rated in four bands.</summary>
    /// <param name="score">The score.</param>
    /// <param name="rating">The expected rating.</param>
    [Theory]
    [InlineData(4, "low")]
    [InlineData(5, "medium")]
    [InlineData(10, "high")]
    [InlineData(15, "critical")]
    public void Rating_FollowsTheBands(int score, string rating) => Assert.Equal(rating, GovRiskRating.Of(score));

    /// <summary>The residual score is computed and never exceeds the inherent one.</summary>
    [Fact]
    public void Score_ChecksTheResidualAgainstTheInherent()
    {
        var risk = new GovRisk { Likelihood = 4, Impact = 3, ResidualLikelihood = 2, ResidualImpact = 2 };
        var tooHigh = new GovRisk { Likelihood = 1, Impact = 1, ResidualLikelihood = 2, ResidualImpact = 1 };
        var partial = new GovRisk { Likelihood = 1, Impact = 1, ResidualLikelihood = 1 };

        GovernanceRisks.Score(risk);
        GovernanceRisks.Score(partial);

        Assert.Equal(12, risk.InherentScore);
        Assert.Equal(4, risk.ResidualScore);
        Assert.Null(partial.ResidualLikelihood);
        Assert.Throws<FieldRuleViolationException>(() => GovernanceRisks.Score(tooHigh));
    }

    /// <summary>Only the declared transitions are allowed.</summary>
    [Fact]
    public void StatusMachine_RefusesUnknownAndUnreachableStatuses()
    {
        GovernanceStatusMachine.EnsureAllowed(GovControlStatuses.Transitions, "draft", "active");

        Assert.Equal("governance_unknown_status", Assert.Throws<FieldRuleViolationException>(() => GovernanceStatusMachine.EnsureAllowed(GovControlStatuses.Transitions, "draft", "x")).Code);
        Assert.Equal("governance_status_not_allowed", Assert.Throws<FieldRuleViolationException>(() => GovernanceStatusMachine.EnsureAllowed(GovControlStatuses.Transitions, "active", "draft")).Code);
    }

    /// <summary>Every frequency has a test interval.</summary>
    [Fact]
    public void Frequencies_HaveTestIntervals()
    {
        Assert.Equal(3, GovControlFrequencies.TestIntervalMonths("daily"));
        Assert.Equal(6, GovControlFrequencies.TestIntervalMonths("monthly"));
        Assert.Equal(7, GovControlFrequencies.All.Count);
    }
}
