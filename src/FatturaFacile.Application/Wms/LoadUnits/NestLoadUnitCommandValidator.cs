// <copyright file="NestLoadUnitCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Validates <see cref="NestLoadUnitCommand"/>.
/// </summary>
public sealed class NestLoadUnitCommandValidator : AbstractValidator<NestLoadUnitCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NestLoadUnitCommandValidator"/> class.
    /// </summary>
    /// <param name="units">The load units.</param>
    public NestLoadUnitCommandValidator(IRepository<LoadUnit> units)
    {
        ArgumentNullException.ThrowIfNull(units);
        this.Check((command, failures) => _ = ContractRules.Filled(failures, "target_load_unit_id", command.TargetLoadUnitId, Presence.Required));
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.TargetLoadUnitId.Value is { } target && !await units.AnyAsync(u => u.Id == target, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "target_load_unit_id", "The selected target load unit id is invalid.");
            }
        });
    }
}
