// <copyright file="ResolveScanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Validates <see cref="ResolveScanCommand"/>.
/// </summary>
public sealed class ResolveScanCommandValidator : AbstractValidator<ResolveScanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ResolveScanCommandValidator"/> class.</summary>
    /// <param name="warehouses">The warehouses.</param>
    public ResolveScanCommandValidator(IRepository<Warehouse> warehouses)
    {
        _ = RuleFor(c => c.Scan).NotEmpty().MaximumLength(1000).OverridePropertyName("scan");
        _ = RuleFor(c => c.DeviceUid).MaximumLength(80).OverridePropertyName("device_uid");
        _ = RuleFor(c => c.WarehouseId)
            .MustAsync(async (id, cancellationToken) => id is null || await warehouses.AnyAsync(w => w.Id == id, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected warehouse id is invalid.")
            .OverridePropertyName("warehouse_id");
    }
}
