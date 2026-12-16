// <copyright file="CreateRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.AnalyticalAccounting.Rules;

/// <summary>Validates <see cref="CreateRuleCommand"/>.</summary>
public sealed class CreateRuleCommandValidator : AbstractValidator<CreateRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRuleCommandValidator"/> class.</summary>
    /// <param name="lookups">The database checks.</param>
    public CreateRuleCommandValidator(CenterLookups lookups)
    {
        this.Check((command, failures) => RuleRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => RuleRules.CheckLookupsAsync(failures, command, lookups, cancellationToken));
    }
}
