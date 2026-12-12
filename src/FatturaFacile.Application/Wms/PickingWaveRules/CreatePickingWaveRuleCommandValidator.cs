// <copyright file="CreatePickingWaveRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Validates <see cref="CreatePickingWaveRuleCommand"/>, worded like the Laravel "PickingWaveRuleRequest".
/// </summary>
public sealed class CreatePickingWaveRuleCommandValidator : AbstractValidator<CreatePickingWaveRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePickingWaveRuleCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public CreatePickingWaveRuleCommandValidator(PickingWaveRuleLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => PickingWaveRuleRules.Check(failures, command, command.WarehouseId, creating: true));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckCreateAsync(failures, command.WarehouseId, command, cancellationToken));
    }
}
