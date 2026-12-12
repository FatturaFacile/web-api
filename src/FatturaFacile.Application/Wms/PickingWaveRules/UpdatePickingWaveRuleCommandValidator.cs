// <copyright file="UpdatePickingWaveRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Validates <see cref="UpdatePickingWaveRuleCommand"/>, worded like the Laravel "PickingWaveRuleRequest" of a PUT.
/// </summary>
public sealed class UpdatePickingWaveRuleCommandValidator : AbstractValidator<UpdatePickingWaveRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdatePickingWaveRuleCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public UpdatePickingWaveRuleCommandValidator(PickingWaveRuleLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => PickingWaveRuleRules.Check(failures, command, default, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckUpdateAsync(failures, command.RuleId, command, cancellationToken));
    }
}
