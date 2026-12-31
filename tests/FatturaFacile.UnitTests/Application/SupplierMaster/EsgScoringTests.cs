// <copyright file="EsgScoringTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.SupplierMaster;

namespace FatturaFacile.UnitTests.Application.SupplierMaster;

/// <summary>The questionnaire scoring.</summary>
public sealed class EsgScoringTests
{
    /// <summary>Each question type scores from 0 to 100.</summary>
    /// <param name="code">The question.</param>
    /// <param name="value">The answer.</param>
    /// <param name="expected">The score.</param>
    [Theory]
    [InlineData("e_iso14001", "true", 100)]
    [InlineData("e_iso14001", "false", 0)]
    [InlineData("e_energy_policy", "partial", 50)]
    [InlineData("e_waste_recycling_rate", "25", 25)]
    [InlineData("s_accident_rate", "5", 75)]
    [InlineData("c_subcontractor_vetting", "audit", 40)]
    public void Score_FollowsTheType(string code, string value, int expected)
    {
        var question = EsgCatalog.Questions.Single(q => string.Equals(q.Code, code, StringComparison.Ordinal));

        Assert.Equal(expected, EsgScoring.Score(question, [value], hasEvidence: false));
    }

    /// <summary>An evidence file answers a file question; anything else stays unanswered.</summary>
    [Fact]
    public void Score_OfAnEmptyAnswer()
    {
        var file = EsgCatalog.Questions.Single(q => string.Equals(q.Code, "c_tax_compliance", StringComparison.Ordinal));

        Assert.Equal(100m, EsgScoring.Score(file, [], hasEvidence: true));
        Assert.Null(EsgScoring.Score(file, [], hasEvidence: false));
    }

    /// <summary>Unanswered required questions count zero and the overall score is the mean of the pillars.</summary>
    [Fact]
    public void Summarise_CountsRequiredQuestions()
    {
        var scores = EsgCatalog.Questions.ToDictionary(q => q.Id, q => string.Equals(q.Pillar, "E", StringComparison.Ordinal) ? (decimal?)100m : null);

        var (pillars, overall) = EsgScoring.Summarise(scores);

        Assert.Equal(100m, pillars["E"]);
        Assert.Equal(0m, pillars["G"]);
        Assert.Equal(25m, overall);
    }

    /// <summary>JSON answers become texts.</summary>
    [Fact]
    public void Values_ReadsScalarsAndArrays()
    {
        using var array = JsonDocument.Parse("[\"audit\",true,3]");

        Assert.Equal(["audit", "true", "3"], EsgScoring.Values(array.RootElement));
        Assert.Empty(EsgScoring.Values(null));
    }
}
