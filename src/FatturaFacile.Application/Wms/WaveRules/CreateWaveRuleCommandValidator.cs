// <copyright file="CreateWaveRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// Validates <see cref="CreateWaveRuleCommand"/>, worded like the Laravel "WaveRuleRequest".
/// </summary>
public sealed class CreateWaveRuleCommandValidator : AbstractValidator<CreateWaveRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateWaveRuleCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public CreateWaveRuleCommandValidator(WaveRuleLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => WaveRuleRules.Check(failures, command, command.WarehouseId, creating: true));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckWarehouseAsync(failures, command.WarehouseId, cancellationToken));
    }
}
