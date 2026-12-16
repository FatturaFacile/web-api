// <copyright file="CartonizePackingSessionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Validates <see cref="CartonizePackingSessionCommand"/>.</summary>
public sealed class CartonizePackingSessionCommandValidator : AbstractValidator<CartonizePackingSessionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CartonizePackingSessionCommandValidator"/> class.</summary>
    /// <param name="lookups">The checks that need the database.</param>
    public CartonizePackingSessionCommandValidator(PackingLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "apply", command.Apply, Presence.RequiredWhenSent);
            _ = ContractRules.Filled(failures, "replace_open", command.ReplaceOpen, Presence.RequiredWhenSent);
            if (command.CartonCodes.Value is { Count: > PackingWorkbenchRules.MaxCartonCodes })
            {
                ContractRules.Add(failures, "carton_codes", "The carton codes field must not have more than 50 items.");
            }
        });
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckCartonCodesAsync(failures, command.CartonCodes, cancellationToken));
    }
}
