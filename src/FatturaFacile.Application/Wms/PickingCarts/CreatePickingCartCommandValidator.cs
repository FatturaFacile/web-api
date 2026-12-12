// <copyright file="CreatePickingCartCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// Validates <see cref="CreatePickingCartCommand"/>.
/// </summary>
public sealed class CreatePickingCartCommandValidator : AbstractValidator<CreatePickingCartCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePickingCartCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The database checks.</param>
    public CreatePickingCartCommandValidator(PickingCartLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Required);
            PickingCartRules.Check(failures, command, creating: true);
        });
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckCreateAsync(failures, command.WarehouseId, command, cancellationToken));
    }
}
