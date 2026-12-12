// <copyright file="CreateCrossDockOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Validates <see cref="CreateCrossDockOrderCommand"/>.
/// </summary>
public sealed class CreateCrossDockOrderCommandValidator : AbstractValidator<CreateCrossDockOrderCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateCrossDockOrderCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public CreateCrossDockOrderCommandValidator(CrossDockLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Required);
            CrossDockLookups.Check(failures, command, Presence.Required);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            await lookups.CheckWarehouseAsync(failures, command.WarehouseId, cancellationToken).ConfigureAwait(false);
            await lookups.CheckReferencesAsync(failures, command, cancellationToken).ConfigureAwait(false);
        });
    }
}
