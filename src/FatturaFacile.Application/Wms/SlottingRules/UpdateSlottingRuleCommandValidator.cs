// <copyright file="UpdateSlottingRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// Validates <see cref="UpdateSlottingRuleCommand"/>, worded like the Laravel "SlottingRuleRequest".
/// </summary>
public sealed class UpdateSlottingRuleCommandValidator : AbstractValidator<UpdateSlottingRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateSlottingRuleCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public UpdateSlottingRuleCommandValidator(SlottingRuleLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => SlottingRuleRules.Check(failures, command, default, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, default, command.TargetZoneId, cancellationToken));
    }
}
