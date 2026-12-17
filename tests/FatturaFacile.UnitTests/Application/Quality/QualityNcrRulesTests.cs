// <copyright file="QualityNcrRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;

namespace FatturaFacile.UnitTests.Application.Quality;

/// <summary>The NCR view and the control chart.</summary>
public sealed class QualityNcrRulesTests
{
    /// <summary>The status follows the non-conformity and its disposition.</summary>
    /// <param name="status">The status.</param>
    /// <param name="disposition">The disposition.</param>
    /// <param name="expected">The NCR status.</param>
    [Theory]
    [InlineData("open", "pending", "open")]
    [InlineData("verification", "scrap", "dispositioned")]
    [InlineData("closed", "scrap", "closed")]
    [InlineData("cancelled", "pending", "cancelled")]
    public void StatusOf_MapsTheNonconformity(string status, string disposition, string expected) =>
        Assert.Equal(expected, NcrVocabulary.StatusOf(status, disposition));

    /// <summary>Source types map to the sources and back.</summary>
    /// <param name="type">The source type.</param>
    /// <param name="source">The source.</param>
    [Theory]
    [InlineData("supplier_defect", "supplier")]
    [InlineData("customer_complaint", "customer_complaint")]
    [InlineData("internal_production", "internal")]
    public void SourceTypes_RoundTrip(string type, string source)
    {
        Assert.Equal(source, NcrVocabulary.SourceOf(type));
        Assert.Equal(type, NcrVocabulary.SourceTypeOf(source));
    }

    /// <summary>Limits, capability and outliers of two subgroups.</summary>
    [Fact]
    public void XbarR_ComputesLimitsAndCapability()
    {
        var chart = XbarRChart.Analyse([(Guid.NewGuid(), [9m, 11m]), (Guid.NewGuid(), [10m, 14m]), (Guid.NewGuid(), [])], 8m, 13m);

        Assert.Equal(11m, chart.CenterLine);
        Assert.Equal(3m, chart.RangeCenter);
        Assert.Equal(16.64m, chart.Ucl);
        Assert.Equal(5.36m, chart.Lcl);
        Assert.Equal(25m, chart.OutOfSpecPct);
        Assert.Equal(2, chart.SubgroupCount);
        Assert.True(chart.Cpk < chart.Cp);
    }

    /// <summary>Without values or with single values there are no limits.</summary>
    [Fact]
    public void XbarR_HandlesMissingData()
    {
        var empty = XbarRChart.Analyse([], null, null);
        var single = XbarRChart.Analyse([(Guid.NewGuid(), [5m])], null, 6m);

        Assert.Null(empty.Mean);
        Assert.Equal(0m, empty.OutOfSpecPct);
        Assert.Null(single.Ucl);
        Assert.Null(single.Sigma);
        Assert.Null(single.Cp);
    }
}
