// <copyright file="CreateLedgerBudgetCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateLedgerBudgetCommandHandlerTests
{
    private readonly BudgetHarness _harness = new();

    [Fact]
    public async Task Handle_AddsADraftOfVersionOneWithTheNotes()
    {
        var year = _harness.Journals.Year.Id;

        var dto = await Handler().Handle(new CreateLedgerBudgetCommand { FiscalYearId = year, Name = "Plan", Notes = "N" }, CancellationToken.None);

        var stored = Assert.Single(_harness.Budgets.Added);
        Assert.Equal((stored.Id, year, "Plan", 1, "draft", "N"), (dto.Id, dto.FiscalYearId, dto.Name, dto.Version, dto.Status, dto.Notes));
        Assert.Null(dto.Lines);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private CreateLedgerBudgetCommandHandler Handler() => new(_harness.Budgets);
}
