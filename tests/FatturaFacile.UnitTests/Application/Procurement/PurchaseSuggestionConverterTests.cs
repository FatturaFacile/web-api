// <copyright file="PurchaseSuggestionConverterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Suggestions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseSuggestionConverterTests : IDisposable
{
    private static readonly DateOnly Today = new(2026, 12, 1);
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Convert_OrdersEverySupplierSeparatelyAndLinksTheSuggestions()
    {
        var alpha = _harness.AddOrderableSupplier("A");
        var beta = _harness.AddOrderableSupplier("B");
        var first = _harness.AddSuggestion("Bolts", 4m, alpha.Id, null, "2026-12-20", 2m);
        var second = _harness.AddSuggestion("Nuts", 6m, alpha.Id, null, "2026-12-10", 1m);
        var third = _harness.AddSuggestion("Washers", 1m, beta.Id, null, null, 3m);

        var orders = await Converter().ConvertAsync([first, second, third], Today, CancellationToken.None);

        Assert.Equal(2, orders.Count);
        var alphaOrder = orders.Single(o => o.SupplierId == alpha.Id);
        var betaOrder = orders.Single(o => o.SupplierId == beta.Id);
        Assert.Equal((TestDays.Of("2026-12-10"), PurchaseSuggestionConverter.OrderNotes, Today), (alphaOrder.ExpectedDeliveryDate, alphaOrder.Notes, alphaOrder.Date));
        Assert.Equal(Today.AddDays(7), betaOrder.ExpectedDeliveryDate);
        Assert.Equal((PurchaseSuggestionStatuses.Converted, (Guid?)alphaOrder.Id), (first.Status, first.PurchaseOrderId));
        Assert.Equal((Guid?)alphaOrder.Id, second.PurchaseOrderId);
        Assert.Equal((Guid?)betaOrder.Id, third.PurchaseOrderId);
    }

    [Fact]
    public async Task Convert_NoRowsCreateNoOrders() =>
        Assert.Empty(await Converter().ConvertAsync([], Today, CancellationToken.None));

    [Fact]
    public Task Convert_RejectsMissingRows() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Converter().ConvertAsync(null!, Today, CancellationToken.None));

    private PurchaseSuggestionConverter Converter() => _harness.Service<PurchaseSuggestionConverter>();
}
