// <copyright file="PurchaseSuggestionGenerator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Suggestions;

/// <summary>
/// Turns the demand of the stock into purchase suggestions (Laravel "PurchaseSuggestionService::suggest"): one open suggestion per
/// source record, priced with the cheapest valid offer, or the offer of the preferred supplier when it has one.
/// </summary>
/// <param name="demand">The demand source.</param>
/// <param name="offers">The offer finder.</param>
/// <param name="suggestions">The purchase suggestions.</param>
/// <param name="tenants">The tenant of the request.</param>
public sealed class PurchaseSuggestionGenerator(IPurchaseDemandSource demand, SupplierOfferFinder offers, IRepository<PurchaseSuggestion> suggestions, ITenantProvider tenants)
{
    /// <summary>
    /// Creates the suggestions that are missing. The caller saves the unit of work.
    /// </summary>
    /// <param name="today">Today, in the time zone of the tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggestions that were created.</returns>
    public Task<IReadOnlyList<PurchaseSuggestion>> GenerateAsync(DateOnly today, CancellationToken cancellationToken) =>
        GenerateCoreAsync(today, cancellationToken);

    private async Task<IReadOnlyList<PurchaseSuggestion>> GenerateCoreAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var created = new List<PurchaseSuggestion>();
        foreach (var need in await demand.ListAsync(today, cancellationToken).ConfigureAwait(false))
        {
            var source = need.Source;
            var sourceId = need.SourceId;
            var exists = await suggestions.AnyAsync(s => s.Source == source && s.SourceId == sourceId && s.Status == PurchaseSuggestionStatuses.Open, cancellationToken).ConfigureAwait(false);
            if (exists || need.Quantity <= 0m)
            {
                continue;
            }

            var found = await offers.FindAsync(need.Sku, need.Quantity, today, cancellationToken).ConfigureAwait(false);
            var offer = found.FirstOrDefault(o => o.SupplierId == need.PreferredSupplierId) ?? found.FirstOrDefault();
            var suggestion = new PurchaseSuggestion(need.Source, need.Description, need.Quantity);
            suggestion.AssignTenant(tenants.TenantId);
            suggestion.SetDemand(need.SourceId, need.StockItemId, need.WarehouseId, need.Uom, need.RequiredBy);
            suggestion.SetOffer(offer?.SupplierId, offer?.SupplierCatalogId, offer?.UnitPrice);
            await suggestions.AddAsync(suggestion, cancellationToken).ConfigureAwait(false);
            created.Add(suggestion);
        }

        return created;
    }
}
