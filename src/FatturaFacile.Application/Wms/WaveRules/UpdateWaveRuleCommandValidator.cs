// <copyright file="UpdateWaveRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// Validates <see cref="UpdateWaveRuleCommand"/>, worded like the Laravel "WaveRuleRequest".
/// </summary>
public sealed class UpdateWaveRuleCommandValidator : AbstractValidator<UpdateWaveRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateWaveRuleCommandValidator"/> class.
    /// </summary>
    public UpdateWaveRuleCommandValidator()
    {
        this.Check((command, failures) => WaveRuleRules.Check(failures, command, default, creating: false));
    }
}
