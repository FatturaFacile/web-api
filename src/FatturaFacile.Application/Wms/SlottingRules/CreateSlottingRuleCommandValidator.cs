// <copyright file="CreateSlottingRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// Validates <see cref="CreateSlottingRuleCommand"/>, worded like the Laravel "SlottingRuleRequest".
/// </summary>
public sealed class CreateSlottingRuleCommandValidator : AbstractValidator<CreateSlottingRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateSlottingRuleCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public CreateSlottingRuleCommandValidator(SlottingRuleLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => SlottingRuleRules.Check(failures, command, command.WarehouseId, creating: true));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command.WarehouseId, command.TargetZoneId, cancellationToken));
    }
}
