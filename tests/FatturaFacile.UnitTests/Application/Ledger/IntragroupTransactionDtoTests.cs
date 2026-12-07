// <copyright file="IntragroupTransactionDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class IntragroupTransactionDtoTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public void From_CopiesTheTransactionWithTextAmounts()
    {
        var group = _harness.AddGroup();
        var transaction = _harness.AddTransaction(group, _harness.Parent, _harness.Subsidiary);
        var depreciation = Guid.NewGuid();
        transaction.Track(80m, 90m, 5, depreciation);

        var dto = IntragroupTransactionDto.From(transaction);

        Assert.Equal((transaction.Id, group.Id, _harness.Parent.Id, _harness.Subsidiary.Id), (dto.Id, dto.GroupId, dto.SellerTenantId, dto.BuyerTenantId));
        Assert.Equal(("inventory", "Stock", "2026-01-10", "EUR"), (dto.AssetType, dto.Description, dto.TransactionDate, dto.Currency));
        Assert.Equal(("150.0000", "100.0000", "50.0000", "80.0000", "90.0000"), (dto.SalePrice, dto.SellerCost, dto.MarginAmount, dto.RemainingPercentage, dto.OpeningRemainingPercentage));
        Assert.Equal((5, depreciation, transaction.AssetAccountId, transaction.ProfitAccountId), (dto.UsefulLifeYears, dto.DepreciationAccountId, dto.AssetAccountId, dto.ProfitAccountId));
        Assert.Null(dto.RelationId);
    }

    [Fact]
    public void From_LeavesTheUnknownAmountsEmpty()
    {
        var group = _harness.AddGroup();
        var relation = Guid.NewGuid();
        var transaction = new FatturaFacile.Domain.Ledger.IntragroupTransaction(group.Id, _harness.Parent.Id, _harness.Subsidiary.Id, "fixed_asset", new DateOnly(2026, 2, 1), Guid.NewGuid(), Guid.NewGuid());
        transaction.Describe(relation, description: null, currency: "chf", salePrice: null, sellerCost: null, marginAmount: null);

        var dto = IntragroupTransactionDto.From(transaction);

        Assert.Equal(relation, dto.RelationId);
        Assert.Equal("CHF", dto.Currency);
        Assert.Null(dto.SalePrice);
        Assert.Null(dto.SellerCost);
        Assert.Null(dto.MarginAmount);
        Assert.Null(dto.OpeningRemainingPercentage);
        Assert.Null(dto.Description);
        Assert.Equal("100.0000", dto.RemainingPercentage);
    }

    [Fact]
    public void From_RejectsANullTransaction() =>
        Assert.Throws<ArgumentNullException>(() => IntragroupTransactionDto.From(null!));
}
