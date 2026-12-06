// <copyright file="PurchaseSuggestionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class PurchaseSuggestionTests
{
    [Fact]
    public void New_StartsOpenWithTheDefaultUnitOfMeasure()
    {
        var suggestion = new PurchaseSuggestion(PurchaseSuggestionSources.ReorderRule, "  Bolts ", 12m);

        Assert.Equal((PurchaseSuggestionSources.ReorderRule, "Bolts", 12m, PurchaseSuggestionStatuses.Open, "PCE"), (suggestion.Source, suggestion.Description, suggestion.Quantity, suggestion.Status, suggestion.Uom));
        Assert.True(suggestion.IsOpen);
        Assert.Null(suggestion.PurchaseOrderId);
    }

    [Fact]
    public void New_RejectsABlankSourceOrDescriptionAndAQuantityThatIsNotPositive()
    {
        Assert.Throws<ArgumentException>(() => new PurchaseSuggestion(" ", "Bolts", 1m));
        Assert.Throws<ArgumentException>(() => new PurchaseSuggestion(PurchaseSuggestionSources.Mrp, " ", 1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PurchaseSuggestion(PurchaseSuggestionSources.Mrp, "Bolts", 0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PurchaseSuggestion(PurchaseSuggestionSources.Mrp, new string('d', PurchaseSuggestion.DescriptionMaxLength + 1), 1m));
    }

    [Fact]
    public void AssignTenant_StampsTheTenant()
    {
        var suggestion = new PurchaseSuggestion(PurchaseSuggestionSources.Mrp, "Bolts", 1m);
        var tenant = Guid.NewGuid();

        suggestion.AssignTenant(tenant);

        Assert.Equal(tenant, suggestion.TenantId);
    }

    [Fact]
    public void SetDemand_RecordsTheSourceTheItemTheWarehouseAndTheDay()
    {
        var suggestion = new PurchaseSuggestion(PurchaseSuggestionSources.SalesOrderLine, "Bolts", 1m);
        var item = Guid.NewGuid();
        var warehouse = Guid.NewGuid();

        suggestion.SetDemand("line-1", item, warehouse, "KG", new DateOnly(2026, 12, 20));

        Assert.Equal(("line-1", item, warehouse, "KG", new DateOnly(2026, 12, 20)), (suggestion.SourceId, suggestion.StockItemId, suggestion.WarehouseId, suggestion.Uom, suggestion.RequiredByDate));
    }

    [Fact]
    public void SetDemand_ABlankUnitOfMeasureFallsBackToTheDefault()
    {
        var suggestion = new PurchaseSuggestion(PurchaseSuggestionSources.Mrp, "Bolts", 1m);
        suggestion.SetDemand(null, null, null, "KG", null);

        suggestion.SetDemand(null, null, null, " ", null);

        Assert.Equal(PurchaseSuggestion.DefaultUom, suggestion.Uom);
        Assert.Null(suggestion.SourceId);
    }

    [Fact]
    public void SetOffer_RecordsTheBestOffer()
    {
        var suggestion = new PurchaseSuggestion(PurchaseSuggestionSources.Mrp, "Bolts", 1m);
        var supplier = Guid.NewGuid();
        var entry = Guid.NewGuid();

        suggestion.SetOffer(supplier, entry, 4.25m);

        Assert.Equal(supplier, suggestion.SupplierId);
        Assert.Equal(entry, suggestion.SupplierCatalogId);
        Assert.Equal(4.25m, suggestion.UnitPrice);
    }

    [Fact]
    public void Convert_LinksTheOrderAndClosesTheSuggestion()
    {
        var suggestion = new PurchaseSuggestion(PurchaseSuggestionSources.Mrp, "Bolts", 1m);
        var order = Guid.NewGuid();

        suggestion.Convert(order);

        Assert.Equal((PurchaseSuggestionStatuses.Converted, (Guid?)order, false), (suggestion.Status, suggestion.PurchaseOrderId, suggestion.IsOpen));
    }

    [Fact]
    public void Dismiss_ClosesTheSuggestion()
    {
        var suggestion = new PurchaseSuggestion(PurchaseSuggestionSources.Mrp, "Bolts", 1m);

        suggestion.Dismiss();

        Assert.Equal(PurchaseSuggestionStatuses.Dismissed, suggestion.Status);
    }

    [Fact]
    public void ConvertAndDismiss_AreRefusedOnceTheSuggestionIsClosed()
    {
        var converted = new PurchaseSuggestion(PurchaseSuggestionSources.Mrp, "Bolts", 1m);
        converted.Convert(Guid.NewGuid());
        var dismissed = new PurchaseSuggestion(PurchaseSuggestionSources.Mrp, "Bolts", 1m);
        dismissed.Dismiss();

        var first = Assert.Throws<BusinessRuleViolationException>(converted.Dismiss);
        _ = Assert.Throws<BusinessRuleViolationException>(() => dismissed.Convert(Guid.NewGuid()));

        Assert.Equal(PurchaseSuggestion.InvalidStatusCode, first.Code);
    }
}
