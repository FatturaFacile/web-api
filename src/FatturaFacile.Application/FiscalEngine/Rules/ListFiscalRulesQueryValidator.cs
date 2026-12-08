// <copyright file="ListFiscalRulesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.FiscalEngine;
using FluentValidation;

namespace FatturaFacile.Application.FiscalEngine.Rules;

/// <summary>
/// Validates the filters of the rule list (Laravel "LookupFiscalRulesRequest").
/// </summary>
public sealed class ListFiscalRulesQueryValidator : AbstractValidator<ListFiscalRulesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListFiscalRulesQueryValidator"/> class.</summary>
    public ListFiscalRulesQueryValidator()
    {
        _ = RuleFor(q => q.Country)
            .Must(FiscalEngineFormats.IsCountry)
            .When(q => !string.IsNullOrEmpty(q.Country))
            .WithMessage("The country field must be 2 letters.")
            .OverridePropertyName("country");
        _ = RuleFor(q => q.RuleType)
            .Must(type => FiscalRuleTypes.All.Contains(type, StringComparer.Ordinal))
            .When(q => !string.IsNullOrEmpty(q.RuleType))
            .WithMessage("The selected rule type is invalid.")
            .OverridePropertyName("rule_type");
        _ = RuleFor(q => q.Code)
            .MaximumLength(FiscalRule.CodeMaxLength)
            .WithMessage("The code field must not be greater than 60 characters.")
            .OverridePropertyName("code");
        _ = RuleFor(q => q.On)
            .Must(value => FiscalEngineFormats.Date(value) is not null)
            .When(q => !string.IsNullOrEmpty(q.On))
            .WithMessage("The on field must match the format Y-m-d.")
            .OverridePropertyName("on");
        _ = RuleFor(q => q.PerPage)
            .Must(value => int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var size) && size is >= 1 and <= ListFiscalRulesQuery.MaxPerPage)
            .When(q => !string.IsNullOrEmpty(q.PerPage))
            .WithMessage("The per page field must be an integer between 1 and 100.")
            .OverridePropertyName("per_page");
    }
}
