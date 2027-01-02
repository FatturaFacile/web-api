// <copyright file="TriggerSurveyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FluentValidation;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The rules of a reported event.
/// </summary>
public sealed class TriggerSurveyCommandValidator : AbstractValidator<TriggerSurveyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TriggerSurveyCommandValidator"/> class.</summary>
    public TriggerSurveyCommandValidator()
    {
        _ = RuleFor(c => c.Event).NotEmpty().Must(v => v is not null && SurveyVocabulary.TriggerEvents.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("event");
        _ = RuleFor(c => c.CustomerId).NotEmpty().OverridePropertyName("customer_id");
        _ = RuleFor(c => c.SourceEntityType).MaximumLength(SurveyDispatch.SourceTypeMaxLength).OverridePropertyName("source_entity_type");
        _ = RuleFor(c => c.Locale).Must(v => v is null || SurveyLocales.Supported.Contains(v, StringComparer.Ordinal)).OverridePropertyName("locale");
        _ = RuleFor(c => c.Dimensions.DepartmentCode).MaximumLength(60).OverridePropertyName("dimensions.department_code");
        _ = RuleFor(c => c.Dimensions.ProductLineCode).MaximumLength(60).OverridePropertyName("dimensions.product_line_code");
        _ = RuleFor(c => c.Dimensions.BranchCode).MaximumLength(60).OverridePropertyName("dimensions.branch_code");
        _ = RuleFor(c => c.Dimensions.CustomerTier).MaximumLength(30).OverridePropertyName("dimensions.customer_tier");
        _ = RuleFor(c => c.Dimensions.Amount).GreaterThanOrEqualTo(0m).OverridePropertyName("dimensions.amount");
    }
}
