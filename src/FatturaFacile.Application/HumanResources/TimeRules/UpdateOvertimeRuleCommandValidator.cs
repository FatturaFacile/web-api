// <copyright file="UpdateOvertimeRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Validates <see cref="UpdateOvertimeRuleCommand"/>.</summary>
public sealed class UpdateOvertimeRuleCommandValidator : AbstractValidator<UpdateOvertimeRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateOvertimeRuleCommandValidator"/> class.</summary>
    public UpdateOvertimeRuleCommandValidator()
    {
        this.Check<UpdateOvertimeRuleCommand>((command, failures) => TimeRulesValidation.Check(failures, command, creating: false));
    }
}
