// <copyright file="ReportDimensionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ReportDimensionsTests
{
    [Fact]
    public void All_ListsTheThreeDimensions() =>
        Assert.Equal(["cost_center", "profit_center", "project"], ReportDimensions.All);

    [Theory]
    [InlineData("cost_center", true)]
    [InlineData("profit_center", true)]
    [InlineData("project", true)]
    [InlineData("Project", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValid_AcceptsOnlyTheDimensions(string? value, bool expected) =>
        Assert.Equal(expected, ReportDimensions.IsValid(value));
}
