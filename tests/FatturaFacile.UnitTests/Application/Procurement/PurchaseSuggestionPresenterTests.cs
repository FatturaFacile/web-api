// <copyright file="PurchaseSuggestionPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Suggestions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseSuggestionPresenterTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void Map_FormatsTheDecimalsWithFourPlaces()
    {
        var supplier = Guid.NewGuid();
        var suggestion = _harness.AddSuggestion("Bolts", 2.5m, supplier, null, "2026-12-20", 3m);

        var dto = PurchaseSuggestionPresenter.Map(suggestion);

        Assert.Equal(("2.5000", "3.0000", "Bolts", "open", (Guid?)supplier), (dto.Quantity, dto.UnitPrice, dto.Description, dto.Status, dto.SupplierId));
        Assert.Equal((suggestion.Id, TestDays.Of("2026-12-20")), (dto.Id, dto.RequiredByDate));
    }

    [Fact]
    public void Map_AMissingPriceStaysNull()
    {
        var dto = PurchaseSuggestionPresenter.Map(_harness.AddSuggestion());

        Assert.Null(dto.UnitPrice);
        Assert.Null(dto.PurchaseOrderId);
    }

    [Fact]
    public void Map_RejectsAMissingSuggestion() =>
        Assert.Throws<ArgumentNullException>(() => PurchaseSuggestionPresenter.Map(null!));
}
