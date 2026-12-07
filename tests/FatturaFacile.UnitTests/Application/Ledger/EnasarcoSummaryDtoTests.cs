// <copyright file="EnasarcoSummaryDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Enasarco;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class EnasarcoSummaryDtoTests
{
    [Fact]
    public void From_AddsUpTheYearAndEachQuarter()
    {
        var harness = new EnasarcoHarness();
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var statements = new[]
        {
            harness.AddStatement(2026, 2, first, 100m),
            harness.AddStatement(2026, 1, first, 600m),
            harness.AddStatement(2026, 1, second, 200m),
        };

        var dto = EnasarcoSummaryDto.From(2026, null, statements);

        Assert.Equal((2026, null, 2, 3), (dto.Year, dto.Quarter, dto.Agents, dto.Statements));
        Assert.Equal((3, "900.00", "900.00", "45.00", "45.00", "90.00"), (dto.Totals.Documents, dto.Totals.Commissions, dto.Totals.SubjectBase, dto.Totals.AgentWithheld, dto.Totals.PrincipalAmount, dto.Totals.TotalDue));
        Assert.Equal([(1, 2, "80.00"), (2, 1, "10.00")], dto.Quarters.Select(q => (q.Quarter, q.Statements, q.Totals.TotalDue)));
    }

    [Fact]
    public void From_KeepsTheQuarterTheSummaryIsLimitedTo()
    {
        var harness = new EnasarcoHarness();

        var dto = EnasarcoSummaryDto.From(2026, 1, [harness.AddStatement(2026, 1, Guid.NewGuid(), 100m)]);

        Assert.Equal((1, 1), (dto.Quarter, dto.Quarters.Count));
    }

    [Fact]
    public void From_NoStatementsGivesZeroTotals()
    {
        var dto = EnasarcoSummaryDto.From(2026, null, []);

        Assert.Equal((0, 0, "0.00", 0), (dto.Agents, dto.Statements, dto.Totals.TotalDue, dto.Quarters.Count));
    }

    [Fact]
    public void From_RejectsMissingStatements() =>
        Assert.Throws<ArgumentNullException>(() => EnasarcoSummaryDto.From(2026, null, null!));
}
