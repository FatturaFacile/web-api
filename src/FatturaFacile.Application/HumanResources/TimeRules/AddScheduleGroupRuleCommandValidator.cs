// <copyright file="AddScheduleGroupRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Validates <see cref="AddScheduleGroupRuleCommand"/>.</summary>
public sealed class AddScheduleGroupRuleCommandValidator : AbstractValidator<AddScheduleGroupRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddScheduleGroupRuleCommandValidator"/> class.</summary>
    public AddScheduleGroupRuleCommandValidator()
    {
        this.Check<AddScheduleGroupRuleCommand>((command, failures) => TimeRulesValidation.Check(failures, command));
    }
}
