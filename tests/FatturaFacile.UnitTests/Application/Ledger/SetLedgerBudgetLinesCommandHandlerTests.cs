// <copyright file="SetLedgerBudgetLinesCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SetLedgerBudgetLinesCommandHandlerTests
{
    private readonly BudgetHarness _harness = new();

    [Fact]
    public async Task Handle_ReplacesTheLinesAndReturnsTheNewOnesInOrder()
    {
        var budget = _harness.AddBudget();
        var other = _harness.AddBudget("Other");
        _ = _harness.AddLine(budget, _harness.Expense, 1, 1m);
        var untouched = _harness.AddLine(other, _harness.Expense, 1, 1m);
        var center = Guid.NewGuid();
        var command = new SetLedgerBudgetLinesCommand
        {
            Id = budget.Id,
            Lines =
            [
                new LedgerBudgetLineInput(_harness.Revenue.Id, center, 6, 60m),
                new LedgerBudgetLineInput(_harness.Revenue.Id, CostCenterId: null, 2, 20m),
            ],
        };

        var dto = await Handler().Handle(command, CancellationToken.None);

        Assert.Equal([2, 6], dto.Lines!.Select(l => l.PeriodNumber));
        Assert.Equal(center, dto.Lines![1].CostCenterId);
        Assert.Equal(3, _harness.Lines.Items.Count);
        Assert.Contains(untouched, _harness.Lines.Items);
        Assert.Equal(2, _harness.Lines.Items.Count(l => l.BudgetId == budget.Id));
    }

    [Fact]
    public async Task Handle_WithoutLinesClearsTheBudget()
    {
        var budget = _harness.AddBudget();
        _ = _harness.AddLine(budget, _harness.Expense, 1, 1m);

        var dto = await Handler().Handle(new SetLedgerBudgetLinesCommand { Id = budget.Id, Lines = null }, CancellationToken.None);

        Assert.Empty(dto.Lines!);
        Assert.Empty(_harness.Lines.Items);
    }

    [Fact]
    public async Task Handle_AnApprovedBudgetIsLocked()
    {
        var budget = _harness.AddBudget();
        budget.Approve(_harness.Ledger.Now, _harness.Ledger.UserId);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(new SetLedgerBudgetLinesCommand { Id = budget.Id, Lines = [] }, CancellationToken.None));

        Assert.Contains("lines", error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_AnUnknownBudgetIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new SetLedgerBudgetLinesCommand { Id = Guid.NewGuid() }, CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private SetLedgerBudgetLinesCommandHandler Handler() => new(_harness.Store, _harness.Lines);
}
