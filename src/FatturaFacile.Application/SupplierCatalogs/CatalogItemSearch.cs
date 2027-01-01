// <copyright file="CatalogItemSearch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierCatalogs;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Builds the article query of the search and of its facets.</summary>
/// <param name="items">The articles.</param>
public sealed class CatalogItemSearch(IRepository<ExternalCatalogItem> items)
{
    /// <summary>Runs the filtered operation.</summary>
    /// <param name="filter">The filter.</param>
    /// <returns>The result of the filtered operation.</returns>
    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Performance", "CA1862:Use the StringComparison method overloads", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "One predicate the database translates.")]
    public IQueryable<ExternalCatalogItem> Filtered(CatalogItemFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        var query = items.Query();
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            foreach (var token in filter.Search.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Take(5))
            {
                var term = token.ToLowerInvariant();
                var key = Gtin.ManufacturerKey(token) ?? "-";
                var gtins = Gtin.Variants(token).ToList();
                query = query.Where(i => (i.ShortDescription != null && i.ShortDescription.ToLower().Contains(term))
                    || (i.ManufacturerCode != null && i.ManufacturerCode.ToLower().Contains(term))
                    || i.SupplierSku.ToLower().Contains(term)
                    || i.ManufacturerKey == key
                    || (i.EanGtin != null && gtins.Contains(i.EanGtin)));
            }
        }

        if (!string.IsNullOrWhiteSpace(filter.EanGtin))
        {
            var variants = Gtin.Variants(filter.EanGtin).ToList();
            query = query.Where(i => i.EanGtin != null && variants.Contains(i.EanGtin));
        }

        if (!string.IsNullOrWhiteSpace(filter.ManufacturerCode))
        {
            var key = Gtin.ManufacturerKey(filter.ManufacturerCode) ?? "-";
            query = query.Where(i => i.ManufacturerKey == key);
        }

        if (filter.SupplierIds.Count > 0)
        {
            var suppliers = filter.SupplierIds.ToList();
            query = query.Where(i => suppliers.Contains(i.SupplierId));
        }

        if (!string.IsNullOrEmpty(filter.EtimClass))
        {
            query = query.Where(i => i.EtimClassCode == filter.EtimClass);
        }

        if (!string.IsNullOrEmpty(filter.MerchandiseGroup))
        {
            query = query.Where(i => i.MerchandiseGroupCode == filter.MerchandiseGroup);
        }

        if (!string.IsNullOrEmpty(filter.AvailabilityStatus))
        {
            query = query.Where(i => i.AvailabilityStatus == filter.AvailabilityStatus);
        }

        if (filter.Promoted is { } promoted)
        {
            query = query.Where(i => i.PromotedProductId != null == promoted);
        }

        if (filter.PriceMin is { } min)
        {
            query = query.Where(i => i.NetPrice >= min);
        }

        if (filter.PriceMax is { } max)
        {
            query = query.Where(i => i.NetPrice <= max);
        }

        return query;
    }
}
