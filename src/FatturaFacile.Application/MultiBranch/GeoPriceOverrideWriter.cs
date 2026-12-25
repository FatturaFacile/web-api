// <copyright file="GeoPriceOverrideWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Replaces the item prices of a geographic price list.</summary>
/// <param name="overrides">The item prices.</param>
/// <param name="products">The products.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GeoPriceOverrideWriter(IRepository<GeographicPriceListItemOverride> overrides, IRepository<CatalogProduct> products, IUnitOfWork unitOfWork)
{
    /// <summary>Checks the rows, removes the current prices and adds the new ones; the caller saves them.</summary>
    /// <param name="listId">The list.</param>
    /// <param name="rows">The new item prices, already validated.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReplaceAsync(Guid listId, IReadOnlyList<GeoPriceOverrideInput> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return ReplaceCoreAsync(listId, rows, cancellationToken);
    }

    private async Task ReplaceCoreAsync(Guid listId, IReadOnlyList<GeoPriceOverrideInput> rows, CancellationToken cancellationToken)
    {
        await EnsureValidAsync(rows, cancellationToken).ConfigureAwait(false);
        foreach (var current in await overrides.ListAsync(o => o.GeoPriceListId == listId, cancellationToken).ConfigureAwait(false))
        {
            overrides.Remove(current);
        }

        // The removals are written first so that the new rows do not collide with the old ones.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            await overrides.AddAsync(
                new GeographicPriceListItemOverride
                {
                    GeoPriceListId = listId,
                    ProductId = row.ProductId!.Value,
                    OverrideUnitPrice = Math.Round(row.OverrideUnitPrice!.Value, 4, MidpointRounding.AwayFromZero),
                    MinQuantity = row.MinQuantity ?? 1m,
                },
                cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task EnsureValidAsync(IReadOnlyList<GeoPriceOverrideInput> rows, CancellationToken cancellationToken)
    {
        var seen = new HashSet<(Guid? Product, decimal From)>();
        if (!rows.All(r => seen.Add((r.ProductId, r.MinQuantity ?? 1m))))
        {
            throw MultiBranchErrors.OverrideDuplicate();
        }

        var ids = rows.Select(r => r.ProductId!.Value).Distinct().ToList();
        var known = (await products.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false)).Select(p => p.Id).ToHashSet();
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        for (var index = 0; index < rows.Count; index++)
        {
            if (!known.Contains(rows[index].ProductId!.Value))
            {
                errors[string.Create(CultureInfo.InvariantCulture, $"overrides.{index}.product_id")] = ["The selected product id is invalid."];
            }
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }
    }
}
