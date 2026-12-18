// <copyright file="CreateOvertimeRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Validates <see cref="CreateOvertimeRuleCommand"/>.</summary>
public sealed class CreateOvertimeRuleCommandValidator : AbstractValidator<CreateOvertimeRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateOvertimeRuleCommandValidator"/> class.</summary>
    public CreateOvertimeRuleCommandValidator()
    {
        this.Check<CreateOvertimeRuleCommand>((command, failures) => TimeRulesValidation.Check(failures, command, creating: true));
    }
}
