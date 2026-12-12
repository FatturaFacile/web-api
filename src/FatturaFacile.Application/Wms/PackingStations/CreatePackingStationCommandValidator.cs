// <copyright file="CreatePackingStationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Validates <see cref="CreatePackingStationCommand"/>.
/// </summary>
public sealed class CreatePackingStationCommandValidator : AbstractValidator<CreatePackingStationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePackingStationCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The database checks.</param>
    public CreatePackingStationCommandValidator(PackingStationLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Required);
            PackingStationRules.Check(failures, command, creating: true);
        });
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckCreateAsync(failures, command.WarehouseId, command.Code, cancellationToken));
    }
}
