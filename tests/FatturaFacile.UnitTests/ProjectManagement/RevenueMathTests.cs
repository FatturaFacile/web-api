// <copyright file="RevenueMathTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Recognition;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>Revenue recognition of long-term contracts.</summary>
public sealed class RevenueMathTests
{
    /// <summary>Cost to cost recognises the contract value times the actual cost over the estimated total cost.</summary>
    [Fact]
    public void PercentageOfCompletion_IsCostToCost()
    {
        var figures = RevenueMath.Recognise(PrjVocabulary.RecognitionPercentage, PrjVocabulary.Active, 1000m, 250m, 500m, overridePercent: null);

        Assert.Equal((0.5m, 500m, 250m, 500m), (figures.Ratio, figures.Revenue, figures.CostOfRevenue, figures.EstimatedTotalCost));
    }

    /// <summary>An actual cost above the budget is the estimated total cost, and the ratio stops at one.</summary>
    [Fact]
    public void PercentageOfCompletion_NeverExceedsTheWhole()
    {
        var figures = RevenueMath.Recognise(PrjVocabulary.RecognitionPercentage, PrjVocabulary.Active, 1000m, 600m, 500m, overridePercent: null);

        Assert.Equal((1m, 1000m, 600m), (figures.Ratio, figures.Revenue, figures.EstimatedTotalCost));
    }

    /// <summary>A percentage stated by a manager replaces the cost ratio.</summary>
    [Fact]
    public void PercentageOfCompletion_TakesTheStatedPercentage()
    {
        var figures = RevenueMath.Recognise(PrjVocabulary.RecognitionPercentage, PrjVocabulary.Active, 1000m, 100m, 0m, overridePercent: 25m);

        Assert.Equal((0.25m, 250m, 100m), (figures.Ratio, figures.Revenue, figures.CostOfRevenue));
    }

    /// <summary>Without cost and budget nothing is recognised.</summary>
    [Fact]
    public void PercentageOfCompletion_WithoutEstimate_RecognisesNothing()
    {
        var figures = RevenueMath.Recognise(PrjVocabulary.RecognitionPercentage, PrjVocabulary.Active, 1000m, 0m, 0m, overridePercent: null);

        Assert.Equal((0m, 0m), (figures.Ratio, figures.Revenue));
    }

    /// <summary>A completed contract recognises nothing until the project is completed or closed.</summary>
    /// <param name="status">The status.</param>
    /// <param name="ratio">The ratio.</param>
    /// <param name="revenue">The revenue.</param>
    /// <param name="cost">The cost.</param>
    [Theory]
    [InlineData("active", 0, 0, 0)]
    [InlineData("completed", 1, 1000, 300)]
    [InlineData("closed", 1, 1000, 300)]
    public void CompletedContract_RecognisesEverythingAtTheEnd(string status, int ratio, int revenue, int cost)
    {
        var figures = RevenueMath.Recognise(PrjVocabulary.RecognitionCompleted, status, 1000m, 300m, 500m, overridePercent: null);

        Assert.Equal((ratio, revenue, cost, 500m), (figures.Ratio, figures.Revenue, figures.CostOfRevenue, figures.EstimatedTotalCost));
    }
}
