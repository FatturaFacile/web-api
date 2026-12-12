// <copyright file="TaskLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// The existence rules of a task body: the warehouse, the stock item and the bins belong to the company.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
public sealed class TaskLookups(IRepository<Warehouse> warehouses, IRepository<StockItem> items, IRepository<WarehouseBin> bins)
{
    /// <summary>Checks the references of a body.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, ITaskBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckCoreAsync(failures, body, cancellationToken);
    }

    /// <summary>Checks the warehouse of a new task.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task CheckWarehouseAsync(ICollection<ValidationFailure> failures, Guid? warehouseId, CancellationToken cancellationToken)
    {
        if (warehouseId is { } id && !await warehouses.AnyAsync(w => w.Id == id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
        }
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, ITaskBody body, CancellationToken cancellationToken)
    {
        if (body.StockItemId.Value is { } item && !await items.AnyAsync(i => i.Id == item, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "stock_item_id", "The selected stock item id is invalid.");
        }

        if (body.SourceBinId.Value is { } source && !await bins.AnyAsync(b => b.Id == source, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "source_bin_id", "The selected source bin id is invalid.");
        }

        if (body.DestinationBinId.Value is { } destination && !await bins.AnyAsync(b => b.Id == destination, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "destination_bin_id", "The selected destination bin id is invalid.");
        }
    }
}
