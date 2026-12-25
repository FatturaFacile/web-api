// <copyright file="GetDssDrillDownQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Validates <see cref="GetDssDrillDownQuery"/>.</summary>
public sealed class GetDssDrillDownQueryValidator : AbstractValidator<GetDssDrillDownQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetDssDrillDownQueryValidator"/> class.</summary>
    /// <param name="filter">The filter validator.</param>
    public GetDssDrillDownQueryValidator(DssFilterInputValidator filter)
    {
        _ = RuleFor(q => q.Filter).SetValidator(filter).OverridePropertyName(string.Empty);
        _ = RuleFor(q => q.Metric).Cascade(CascadeMode.Stop)
            .NotEmpty().OverridePropertyName("metric").WithMessage("The metric field is required.")
            .Must(v => DssVocabulary.Metrics.Contains(v, StringComparer.Ordinal)).WithMessage("The selected metric is invalid.");
        _ = RuleFor(q => q.EntityType)
            .Must(v => v is null || DssVocabulary.EntityTypes.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("entity_type")
            .WithMessage("The selected entity type is invalid.");
        _ = RuleFor(q => q.EntityType)
            .NotEmpty().When(q => !string.IsNullOrEmpty(q.EntityId))
            .OverridePropertyName("entity_type")
            .WithMessage("The entity type field is required when entity id is present.");
        _ = RuleFor(q => q.EntityId)
            .NotEmpty().When(q => !string.IsNullOrEmpty(q.EntityType))
            .OverridePropertyName("entity_id")
            .WithMessage("The entity id field is required when entity type is present.");
        _ = RuleFor(q => q.EntityId)
            .Must(v => v is null || Guid.TryParse(v, out _))
            .OverridePropertyName("entity_id")
            .WithMessage("The entity id field must be a valid UUID.");
        _ = RuleFor(q => q.Page).GreaterThanOrEqualTo(1).OverridePropertyName("page").WithMessage("The page field must be at least 1.");
        _ = RuleFor(q => q.PerPage)
            .InclusiveBetween(1, DssVocabulary.MaxPageSize)
            .OverridePropertyName("per_page")
            .WithMessage("The per page field must be between 1 and 200.");
    }
}
