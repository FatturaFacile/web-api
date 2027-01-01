// <copyright file="ComparisonOfferFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.SupplierCatalogs;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Finds the cheapest article of each supplier for a material, by GTIN and then by part number.</summary>
/// <param name="data">The tables.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="clock">The clock.</param>
public sealed class ComparisonOfferFinder(ComparisonRepositories data, CatalogSuppliers suppliers, IDateTimeProvider clock)
{
    private const int MaxOffers = 100;

    /// <summary>Runs the find async operation.</summary>
    /// <param name="material">The material.</param>
    /// <param name="baseCurrency">The base currency.</param>
    /// <param name="warnings">The warnings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result of the find async operation.</returns>
    public Task<IReadOnlyList<ComparisonOffer>> FindAsync(ComparisonMaterial material, string baseCurrency, ICollection<string> warnings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(material);
        ArgumentNullException.ThrowIfNull(warnings);
        return FindCoreAsync(material, baseCurrency, warnings, cancellationToken);
    }

    private static bool SameMaker(string? wanted, string? actual) => (wanted, actual) switch
    {
        (null, _) or (_, null) => true,
        _ => actual.Contains(wanted, StringComparison.OrdinalIgnoreCase) || wanted.Contains(actual, StringComparison.OrdinalIgnoreCase),
    };

    private static bool Sellable(ExternalCatalogItem item, DateOnly today)
    {
        var started = item.ValidFrom is null || item.ValidFrom <= today;
        var running = item.ValidUntil is null || item.ValidUntil >= today;
        return started && running && !string.Equals(item.AvailabilityStatus, CatalogVocabulary.Discontinued, StringComparison.Ordinal);
    }

    private async Task<IReadOnlyList<ComparisonOffer>> FindCoreAsync(ComparisonMaterial material, string baseCurrency, ICollection<string> warnings, CancellationToken cancellationToken)
    {
        var seed = material.ItemId is { } itemId ? await data.Items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) : null;
        var variants = Gtin.Variants(material.EanGtin ?? seed?.EanGtin).ToList();
        var key = Gtin.ManufacturerKey(material.ManufacturerCode ?? seed?.ManufacturerCode);
        var rows = variants.Count == 0
            ? []
            : await data.Items.ListAsync(i => i.EanGtin != null && variants.Contains(i.EanGtin), cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0 && key is not null)
        {
            var maker = material.ManufacturerName ?? seed?.ManufacturerName;
            var sameKey = await data.Items.ListAsync(i => i.ManufacturerKey == key, cancellationToken).ConfigureAwait(false);
            rows = sameKey.Where(i => SameMaker(maker, i.ManufacturerName)).ToList();
        }

        if (rows.Count == 0 && seed is not null)
        {
            rows = [seed];
        }

        var today = DateOnly.FromDateTime(clock.UtcNow);
        var usable = rows
            .Where(i => Sellable(i, today))
            .Take(MaxOffers)
            .ToList();
        var names = await suppliers.NamesAsync(usable.Select(i => i.SupplierId), cancellationToken).ConfigureAwait(false);
        var offers = new List<ComparisonOffer>();
        foreach (var item in usable)
        {
            var rate = await ComparisonCurrencies.RateAsync(data.Rates, item.Currency, baseCurrency, cancellationToken).ConfigureAwait(false);
            if (rate is not { } value)
            {
                warnings.Add("rate_missing:" + item.Currency);
                continue;
            }

            offers.Add(new ComparisonOffer
            {
                ItemId = item.Id,
                SupplierId = item.SupplierId,
                SupplierName = names.GetValueOrDefault(item.SupplierId),
                SupplierSku = item.SupplierSku,
                Description = item.ShortDescription,
                Currency = item.Currency,
                ExchangeRate = value,
                NetUnit = CatalogMath.Round(item.NetPrice * value),
                ListUnit = CatalogMath.Round(CatalogMath.UnitList(item.ListPrice, item.PriceUnitMultiplier) * value),
                Moq = item.Moq,
                OrderMultiple = item.OrderMultiple,
                LeadTimeDays = item.LeadTimeDays,
            });
        }

        return [.. offers.GroupBy(o => o.SupplierId).Select(g => g.OrderBy(o => o.NetUnit).First()).OrderBy(o => o.NetUnit)];
    }
}
