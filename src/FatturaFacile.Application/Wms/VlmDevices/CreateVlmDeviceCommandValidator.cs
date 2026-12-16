// <copyright file="CreateVlmDeviceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Validates <see cref="CreateVlmDeviceCommand"/>.
/// </summary>
public sealed class CreateVlmDeviceCommandValidator : AbstractValidator<CreateVlmDeviceCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateVlmDeviceCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public CreateVlmDeviceCommandValidator(VlmDeviceLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Required);
            VlmDeviceRules.Check(failures, command, creating: true);
        });
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckCreateAsync(failures, command, cancellationToken));
    }
}
