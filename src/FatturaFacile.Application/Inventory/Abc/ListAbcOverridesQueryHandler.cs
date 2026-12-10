// <copyright file="ListAbcOverridesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// Handles <see cref="ListAbcOverridesQuery"/>.
/// </summary>
/// <param name="overrides">The manual class decisions.</param>
public sealed class ListAbcOverridesQueryHandler(IRepository<InventoryAbcOverride> overrides)
    : IRequestHandler<ListAbcOverridesQuery, IReadOnlyList<AbcOverrideDto>>
{
    /// <summary>
    /// The most decisions a list holds.
    /// </summary>
    public const int Limit = 200;

    /// <inheritdoc/>
    public Task<IReadOnlyList<AbcOverrideDto>> Handle(ListAbcOverridesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AbcOverrideDto>> HandleCoreAsync(ListAbcOverridesQuery request, CancellationToken cancellationToken)
    {
        if (request.FilterRequested && request.StockItemId is null)
        {
            return [];
        }

        var itemId = request.StockItemId;
        var rows = itemId is { } id
            ? await overrides.ListAsync(o => o.StockItemId == id, cancellationToken).ConfigureAwait(false)
            : await overrides.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(o => o.SetAt).ThenBy(o => o.Id).Take(Limit).Select(AbcOverrideDto.From)];
    }
}
