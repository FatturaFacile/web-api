// <copyright file="LoadUnitContentLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// The rules of the pack and unpack form (Laravel "LoadUnitContentRequest").
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="lots">The lots.</param>
public sealed class LoadUnitContentLookups(IRepository<StockItem> items, IRepository<StockLot> lots)
{
    /// <summary>Checks the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="stockItemId">The stock item.</param>
    /// <param name="quantity">The quantity.</param>
    public static void Check(ICollection<ValidationFailure> failures, Optional<Guid?> stockItemId, Optional<decimal?> quantity)
    {
        ArgumentNullException.ThrowIfNull(failures);
        _ = ContractRules.Filled(failures, "stock_item_id", stockItemId, Presence.Required);
        ContractRules.Amount(failures, "quantity", quantity, Presence.Required, min: 0m, max: null, minExclusive: true);
    }

    /// <summary>Checks that the item and the lot exist.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="stockItemId">The stock item.</param>
    /// <param name="lotId">The lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task CheckReferencesAsync(ICollection<ValidationFailure> failures, Optional<Guid?> stockItemId, Optional<Guid?> lotId, CancellationToken cancellationToken)
    {
        if (stockItemId.Value is { } item && !await items.AnyAsync(i => i.Id == item, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "stock_item_id", "The selected stock item id is invalid.");
        }

        if (lotId.Value is { } lot && !await lots.AnyAsync(l => l.Id == lot, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "lot_id", "The selected lot id is invalid.");
        }
    }
}
