// <copyright file="ToleranceEvaluatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.Inspections;
using FatturaFacile.Domain.QualityMaintenance;

namespace FatturaFacile.UnitTests.Application.QualityMaintenance;

/// <summary>Tests of <see cref="ToleranceEvaluator"/>.</summary>
public sealed class ToleranceEvaluatorTests
{
    /// <summary>Measures are placed against two limits.</summary>
    /// <param name="measured">The measure.</param>
    /// <param name="expected">The outcome.</param>
    [Theory]
    [InlineData(10.1, "pass")]
    [InlineData(9, "warning_near_limit")]
    [InlineData(19.5, "warning_near_limit")]
    [InlineData(8.9, "fail")]
    [InlineData(20.1, "fail")]
    public void Quantitative_WithTwoLimits(double measured, string expected) =>
        Assert.Equal(expected, ToleranceEvaluator.Quantitative(Math.Round((decimal)measured, 8, MidpointRounding.ToEven), 9m, 20m, 10m, nominal: null));

    /// <summary>A single limit uses the nominal distance or the limit itself.</summary>
    [Fact]
    public void Quantitative_WithOneOrNoLimit()
    {
        Assert.Equal("pass", ToleranceEvaluator.Quantitative(5m, lsl: null, usl: null, 10m, nominal: null));
        Assert.Equal("warning_near_limit", ToleranceEvaluator.Quantitative(99m, lsl: null, 100m, 10m, nominal: 80m));
        Assert.Equal("pass", ToleranceEvaluator.Quantitative(97m, lsl: null, 100m, 10m, nominal: 80m));
        Assert.Equal("warning_near_limit", ToleranceEvaluator.Quantitative(105m, 100m, usl: null, 10m, nominal: null));
    }

    /// <summary>Each characteristic type reads its own value.</summary>
    [Fact]
    public void Evaluate_ByType()
    {
        var attribute = new QmcInspectionResult { InspectionType = "attribute", MaxDefects = 1 };
        var qualitative = new QmcInspectionResult { InspectionType = "qualitative" };
        var quantitative = new QmcInspectionResult { InspectionType = "quantitative", Lsl = 1m };

        Assert.Equal("fail", ToleranceEvaluator.Evaluate(attribute, new InspectionResultInput { DefectCount = 2 }));
        Assert.Equal("pass", ToleranceEvaluator.Evaluate(attribute, new InspectionResultInput { DefectCount = 1 }));
        Assert.Null(ToleranceEvaluator.Evaluate(attribute, new InspectionResultInput()));
        Assert.Equal("fail", ToleranceEvaluator.Evaluate(qualitative, new InspectionResultInput { QualitativeResult = "fail" }));
        Assert.Null(ToleranceEvaluator.Evaluate(quantitative, new InspectionResultInput()));
        Assert.Equal("pass", ToleranceEvaluator.Evaluate(quantitative, new InspectionResultInput { MeasuredValue = 5m }));
    }

    /// <summary>The disposition follows the worst result.</summary>
    /// <param name="outcome">The outcome.</param>
    /// <param name="severity">The severity.</param>
    /// <param name="expected">The status.</param>
    [Theory]
    [InlineData("pass", "critical", "passed")]
    [InlineData("warning_near_limit", "minor", "conditionally_approved")]
    [InlineData("fail", "minor", "conditionally_approved")]
    [InlineData("fail", "major", "rejected")]
    public void Disposition_FollowsTheWorstResult(string outcome, string severity, string expected) =>
        Assert.Equal(expected, ToleranceEvaluator.Disposition([new QmcInspectionResult { Outcome = outcome, Severity = severity }]));
}
