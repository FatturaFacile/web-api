// <copyright file="CreateClassCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Classes;

/// <summary>Validates <see cref="CreateClassCommand"/>.</summary>
public sealed class CreateClassCommandValidator : AbstractValidator<CreateClassCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateClassCommandValidator"/> class.</summary>
    /// <param name="classes">The classes.</param>
    public CreateClassCommandValidator(IRepository<AssetClass> classes)
    {
        ArgumentNullException.ThrowIfNull(classes);
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "code", command.Code, Presence.Required, 60);
            ContractRules.Text(failures, "name", command.Name, Presence.Required, 150);
            ContractRules.OneOf(failures, "criticality", command.Criticality, Presence.Optional, AssetLookups.Criticalities);
            ClmValidation.Whole(failures, "default_maintenance_interval_days", command.DefaultMaintenanceIntervalDays, Presence.Optional, 1, 3650);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.Code.Value is { Length: > 0 and <= 60 } code && await classes.AnyAsync(c => c.Code == code, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "code", "The code has already been taken.");
            }
        });
    }
}
