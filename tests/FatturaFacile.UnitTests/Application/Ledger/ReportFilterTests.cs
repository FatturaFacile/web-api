// <copyright file="ReportFilterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ReportFilterTests
{
    [Theory]
    [InlineData(null, "statutory")]
    [InlineData("", "statutory")]
    [InlineData("01", "statutory")]
    [InlineData("tax", "tax")]
    [InlineData("02", "tax")]
    [InlineData("ifrs", "ifrs")]
    [InlineData("03", "ifrs")]
    public void From_ResolvesTheBookFromItsNameOrCode(string? ledger, string expected) =>
        Assert.Equal(expected, ReportFilter.From(ledger, null, null, null).LedgerType);

    [Fact]
    public void From_KeepsTheDimensions()
    {
        var (cost, profit, project) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        var filter = ReportFilter.From("tax", cost, profit, project);

        Assert.Equal((cost, profit, project), (filter.CostCenterId, filter.ProfitCenterId, filter.ProjectId));
    }
}
