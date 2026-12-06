// <copyright file="PurchaseSuggestionFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Suggestions;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>Builders for the purchase suggestion tests.</summary>
public static class PurchaseSuggestionFixtures
{
    /// <summary>Adds a suggestion to the in-memory store.</summary>
    /// <param name="harness">The harness.</param>
    /// <param name="description">The description.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="supplierId">The offered supplier.</param>
    /// <param name="catalogId">The offered catalogue entry.</param>
    /// <param name="required">The required-by day.</param>
    /// <param name="unitPrice">The offered price.</param>
    /// <returns>The suggestion.</returns>
    public static PurchaseSuggestion AddSuggestion(this ProcurementHarness harness, string description = "Bolts", decimal quantity = 10m, Guid? supplierId = null, Guid? catalogId = null, string? required = null, decimal? unitPrice = null)
    {
        ArgumentNullException.ThrowIfNull(harness);
        var suggestion = new PurchaseSuggestion(PurchaseSuggestionSources.ReorderRule, description, quantity);
        suggestion.AssignTenant(harness.Tenant);
        suggestion.SetDemand("src-" + description, null, null, "PCE", required is null ? null : TestDays.Of(required));
        suggestion.SetOffer(supplierId, catalogId, unitPrice);
        harness.Repository<PurchaseSuggestion>().Items.Add(suggestion);
        return suggestion;
    }

    /// <summary>Creates a demand row.</summary>
    /// <param name="sourceId">The source id.</param>
    /// <param name="sku">The SKU.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="preferred">The preferred supplier.</param>
    /// <returns>The demand.</returns>
    public static PurchaseDemand Demand(string sourceId, string sku, decimal quantity, Guid? preferred = null) =>
        new(PurchaseSuggestionSources.Mrp, sourceId, Guid.NewGuid(), null, sku, "Need " + sku, quantity, "KG", TestDays.Of("2026-12-20"), preferred);
}
