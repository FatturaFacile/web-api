// <copyright file="UpdateRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.AnalyticalAccounting.Rules;

/// <summary>Validates <see cref="UpdateRuleCommand"/>.</summary>
public sealed class UpdateRuleCommandValidator : AbstractValidator<UpdateRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateRuleCommandValidator"/> class.</summary>
    /// <param name="lookups">The database checks.</param>
    public UpdateRuleCommandValidator(CenterLookups lookups)
    {
        this.Check((command, failures) => RuleRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => RuleRules.CheckLookupsAsync(failures, command, lookups, cancellationToken));
    }
}
