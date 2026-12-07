// <copyright file="CreateIntragroupTransactionCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateIntragroupTransactionCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_DerivesTheMarginFromPriceAndCostAndUsesTheDefaults()
    {
        var group = _harness.AddGroup();

        var dto = await Handler().Handle(Command(group.Id) with { SalePrice = 150m, SellerCost = 100m }, CancellationToken.None);

        var stored = Assert.Single(_harness.Transactions.Added);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal(group.Id, stored.GroupId);
        Assert.Equal(("50.0000", "100.0000", "EUR"), (dto.MarginAmount, dto.RemainingPercentage, dto.Currency));
        Assert.Null(dto.UsefulLifeYears);
        Assert.Null(dto.DepreciationAccountId);
    }

    [Fact]
    public async Task Handle_AStatedMarginWinsAndTheTrackingIsKept()
    {
        var group = _harness.AddGroup();
        var relation = Guid.NewGuid();
        var depreciation = Guid.NewGuid();

        var dto = await Handler().Handle(
            Command(group.Id) with
            {
                RelationId = relation,
                Description = "Machine",
                Currency = "CHF",
                SalePrice = 150m,
                SellerCost = 100m,
                MarginAmount = 20m,
                RemainingPercentage = 75m,
                OpeningRemainingPercentage = 90m,
                UsefulLifeYears = 8,
                DepreciationAccountId = depreciation,
            },
            CancellationToken.None);

        Assert.Equal(("20.0000", "75.0000", "90.0000", "CHF", "Machine"), (dto.MarginAmount, dto.RemainingPercentage, dto.OpeningRemainingPercentage, dto.Currency, dto.Description));
        Assert.Equal((relation, 8, depreciation), (dto.RelationId, dto.UsefulLifeYears, dto.DepreciationAccountId));
    }

    [Fact]
    public async Task Handle_AnUnknownGroupIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(Command(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.GroupNotFound, error.Code);
        Assert.Empty(_harness.Transactions.Added);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private CreateIntragroupTransactionCommand Command(Guid groupId) => new(groupId)
    {
        SellerTenantId = _harness.Parent.Id,
        BuyerTenantId = _harness.Subsidiary.Id,
        AssetType = "inventory",
        TransactionDate = new DateOnly(2026, 1, 20),
        AssetAccountId = Guid.NewGuid(),
        ProfitAccountId = Guid.NewGuid(),
    };

    private CreateIntragroupTransactionCommandHandler Handler() => new(_harness.Store, _harness.Transactions);
}
