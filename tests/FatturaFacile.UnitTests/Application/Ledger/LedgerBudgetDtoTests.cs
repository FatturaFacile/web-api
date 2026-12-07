// <copyright file="LedgerBudgetDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerBudgetDtoTests
{
    [Fact]
    public void From_WithoutLinesLeavesThemOut()
    {
        var budget = new LedgerBudget(Guid.NewGuid(), "Plan", 2);
        budget.Annotate("Note");

        var dto = LedgerBudgetDto.From(budget, lines: null);

        Assert.Equal((budget.Id, "Plan", 2, "draft", "Note"), (dto.Id, dto.Name, dto.Version, dto.Status, dto.Notes));
        Assert.Null(dto.Lines);
        Assert.Null(dto.ApprovedAt);
        Assert.Null(dto.ApprovedBy);
    }

    [Fact]
    public void From_WithLinesAndApprovalFormatsThem()
    {
        var budget = new LedgerBudget(Guid.NewGuid(), "Plan", 1);
        var by = Guid.NewGuid();
        budget.Approve(new DateTime(2026, 3, 31, 10, 0, 0, DateTimeKind.Utc), by);
        var line = new LedgerBudgetLine(budget.Id, Guid.NewGuid(), costCenterId: null, 1, 5m);

        var dto = LedgerBudgetDto.From(budget, [line]);

        Assert.Equal(("2026-03-31T10:00:00+00:00", by), (dto.ApprovedAt, dto.ApprovedBy));
        Assert.Equal("5.0000", Assert.Single(dto.Lines!).Amount);
    }

    [Fact]
    public void From_RejectsANullBudget() =>
        Assert.Throws<ArgumentNullException>(() => LedgerBudgetDto.From(null!, lines: null));
}
