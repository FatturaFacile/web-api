// <copyright file="PlanWaveCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Waves;

/// <summary>
/// Validates <see cref="PlanWaveCommand"/> (the inline rules of the Laravel "WaveActionController::plan").
/// </summary>
public sealed class PlanWaveCommandValidator : AbstractValidator<PlanWaveCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PlanWaveCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public PlanWaveCommandValidator(WaveLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => _ = ContractRules.Filled(failures, "wave_rule_id", command.WaveRuleId, Presence.Required));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckRuleAsync(failures, command.WaveRuleId, cancellationToken));
    }
}
