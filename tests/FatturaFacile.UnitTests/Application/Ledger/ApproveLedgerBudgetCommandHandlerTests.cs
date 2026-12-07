// <copyright file="ApproveLedgerBudgetCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ApproveLedgerBudgetCommandHandlerTests
{
    private readonly BudgetHarness _harness = new();

    [Fact]
    public async Task Handle_ApprovesWithTheSignedInUserAtTheCurrentInstant()
    {
        var budget = _harness.AddBudget();

        var dto = await Handler().Handle(new ApproveLedgerBudgetCommand(budget.Id), CancellationToken.None);

        Assert.Equal(("approved", _harness.Ledger.UserId), (dto.Status, dto.ApprovedBy));
        Assert.Equal("2027-01-15T10:00:00+00:00", dto.ApprovedAt);
        Assert.Null(dto.Lines);
    }

    [Fact]
    public async Task Handle_ApprovingAgainKeepsTheFirstApproval()
    {
        var budget = _harness.AddBudget();
        _ = await Handler().Handle(new ApproveLedgerBudgetCommand(budget.Id), CancellationToken.None);
        _harness.Ledger.Now = _harness.Ledger.Now.AddDays(3);

        var dto = await Handler().Handle(new ApproveLedgerBudgetCommand(budget.Id), CancellationToken.None);

        Assert.Equal("2027-01-15T10:00:00+00:00", dto.ApprovedAt);
    }

    [Fact]
    public async Task Handle_AnUnknownBudgetIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ApproveLedgerBudgetCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ApproveLedgerBudgetCommandHandler Handler() => new(_harness.Store, _harness.Budgets, _harness.Ledger.ActorService);
}
