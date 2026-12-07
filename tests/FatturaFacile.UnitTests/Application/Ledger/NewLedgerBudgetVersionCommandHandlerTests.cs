// <copyright file="NewLedgerBudgetVersionCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class NewLedgerBudgetVersionCommandHandlerTests
{
    private readonly BudgetHarness _harness = new();

    [Fact]
    public async Task Handle_CopiesTheBudgetIntoANewDraftOneVersionAboveTheHighest()
    {
        var source = _harness.AddBudget("Plan", 1);
        source.Annotate("Note");
        source.Approve(_harness.Ledger.Now, _harness.Ledger.UserId);
        _ = _harness.AddBudget("Plan", 3);
        _ = _harness.AddBudget("Other", 9);
        var center = Guid.NewGuid();
        _ = _harness.AddLine(source, _harness.Revenue, 2, 20m, center);
        _ = _harness.AddLine(source, _harness.Expense, 1, 10m);

        var dto = await Handler().Handle(new NewLedgerBudgetVersionCommand(source.Id), CancellationToken.None);

        Assert.Equal((4, "Plan", "draft", "Note"), (dto.Version, dto.Name, dto.Status, dto.Notes));
        Assert.NotEqual(source.Id, dto.Id);
        Assert.Null(dto.ApprovedAt);
        Assert.Equal([1, 2], dto.Lines!.Select(l => l.PeriodNumber));
        Assert.Equal(center, dto.Lines![1].CostCenterId);
        Assert.Equal(4, _harness.Lines.Items.Count);
        Assert.True(source.IsApproved);
        Assert.Equal(2, _harness.Lines.Items.Count(l => l.BudgetId == source.Id));
    }

    [Fact]
    public async Task Handle_AnUnknownBudgetIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new NewLedgerBudgetVersionCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private NewLedgerBudgetVersionCommandHandler Handler() => new(_harness.Store, _harness.Budgets, _harness.Lines);
}
