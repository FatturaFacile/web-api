// <copyright file="CreateIntragroupDividendCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateIntragroupDividendCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_AddsTheDividendAndReturnsIt()
    {
        var group = _harness.AddGroup();
        var income = Guid.NewGuid();
        var equity = Guid.NewGuid();

        var dto = await Handler().Handle(
            new CreateIntragroupDividendCommand(group.Id)
            {
                PayerTenantId = _harness.Subsidiary.Id,
                ReceiverTenantId = _harness.Parent.Id,
                DividendDate = new DateOnly(2026, 3, 31),
                Amount = 12.5m,
                IncomeAccountId = income,
                EquityAccountId = equity,
            },
            CancellationToken.None);

        var stored = Assert.Single(_harness.Dividends.Added);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal((group.Id, _harness.Subsidiary.Id, _harness.Parent.Id), (stored.GroupId, stored.PayerTenantId, stored.ReceiverTenantId));
        Assert.Equal(("2026-03-31", "12.5000", income, equity), (dto.DividendDate, dto.Amount, dto.IncomeAccountId, dto.EquityAccountId));
    }

    [Fact]
    public async Task Handle_AnUnknownGroupIsNotFound()
    {
        var command = new CreateIntragroupDividendCommand(Guid.NewGuid());

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(command, CancellationToken.None));

        Assert.Equal(ConsolidationErrors.GroupNotFound, error.Code);
        Assert.Empty(_harness.Dividends.Added);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private CreateIntragroupDividendCommandHandler Handler() => new(_harness.Store, _harness.Dividends);
}
