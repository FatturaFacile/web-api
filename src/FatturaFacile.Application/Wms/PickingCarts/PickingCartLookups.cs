// <copyright file="PickingCartLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// The checks of a picking cart that read the database: the warehouse and the unique code and barcode.
/// </summary>
/// <param name="carts">The carts.</param>
/// <param name="warehouses">The warehouses.</param>
public sealed class PickingCartLookups(IRepository<PickingCart> carts, IRepository<Warehouse> warehouses)
{
    /// <summary>
    /// Checks the warehouse, the code and the barcode of a cart to create.
    /// </summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="body">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckCreateAsync(ICollection<ValidationFailure> failures, Optional<Guid?> warehouseId, IPickingCartBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckCreateCoreAsync(failures, warehouseId, body, cancellationToken);
    }

    /// <summary>
    /// Checks the code and the barcode of a cart to change.
    /// </summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="body">The fields.</param>
    /// <param name="cartId">The cart being changed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckUniqueAsync(ICollection<ValidationFailure> failures, IPickingCartBody body, Guid? cartId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckUniqueCoreAsync(failures, body, cartId, cancellationToken);
    }

    private async Task CheckCreateCoreAsync(ICollection<ValidationFailure> failures, Optional<Guid?> warehouseId, IPickingCartBody body, CancellationToken cancellationToken)
    {
        if (warehouseId.Value is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
            return;
        }

        if (warehouseId.Value is not null)
        {
            await CheckUniqueCoreAsync(failures, body, ignored: null, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task CheckUniqueCoreAsync(ICollection<ValidationFailure> failures, IPickingCartBody body, Guid? ignored, CancellationToken cancellationToken)
    {
        if (body.Code.Value is { Length: > 0 and <= PickingCart.CodeMaxLength } code
            && await carts.AnyAsync(c => c.Code == code && c.Id != ignored, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", "The code has already been taken.");
        }

        if (body.Barcode.Value is { Length: > 0 and <= PickingCart.BarcodeMaxLength } barcode
            && await carts.AnyAsync(c => c.Barcode == barcode && c.Id != ignored, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "barcode", "The barcode has already been taken.");
        }
    }
}
