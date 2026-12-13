// <copyright file="CloseManifestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// Validates <see cref="CloseManifestCommand"/>.
/// </summary>
public sealed class CloseManifestCommandValidator : AbstractValidator<CloseManifestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CloseManifestCommandValidator"/> class.</summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="carriers">The carriers.</param>
    public CloseManifestCommandValidator(IRepository<Warehouse> warehouses, IRepository<ShippingCarrier> carriers)
    {
        ArgumentNullException.ThrowIfNull(warehouses);
        ArgumentNullException.ThrowIfNull(carriers);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Required);
            _ = ContractRules.Filled(failures, "shipping_carrier_id", command.ShippingCarrierId, Presence.Required);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.WarehouseId.Value is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
            }

            if (command.ShippingCarrierId.Value is { } carrier && !await carriers.AnyAsync(c => c.Id == carrier, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "shipping_carrier_id", "The selected shipping carrier id is invalid.");
            }
        });
    }
}
