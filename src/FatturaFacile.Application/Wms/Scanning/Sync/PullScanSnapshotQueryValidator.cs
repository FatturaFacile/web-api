// <copyright file="PullScanSnapshotQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>
/// Validates <see cref="PullScanSnapshotQuery"/>.
/// </summary>
public sealed class PullScanSnapshotQueryValidator : AbstractValidator<PullScanSnapshotQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PullScanSnapshotQueryValidator"/> class.</summary>
    /// <param name="warehouses">The warehouses.</param>
    public PullScanSnapshotQueryValidator(IRepository<Warehouse> warehouses)
    {
        _ = RuleFor(q => q.Limit).InclusiveBetween(1, 5000).OverridePropertyName("limit");
        _ = RuleFor(q => q.Offset).GreaterThanOrEqualTo(0).OverridePropertyName("offset");
        _ = RuleFor(q => q.DeviceUid).MaximumLength(80).OverridePropertyName("device_uid");
        _ = RuleFor(q => q.WarehouseId)
            .MustAsync(async (id, cancellationToken) => id is null || await warehouses.AnyAsync(w => w.Id == id, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected warehouse id is invalid.")
            .OverridePropertyName("warehouse_id");
    }
}
