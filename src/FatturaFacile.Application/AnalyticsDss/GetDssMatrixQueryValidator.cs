// <copyright file="GetDssMatrixQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Validates <see cref="GetDssMatrixQuery"/>.</summary>
public sealed class GetDssMatrixQueryValidator : AbstractValidator<GetDssMatrixQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetDssMatrixQueryValidator"/> class.</summary>
    /// <param name="filter">The filter validator.</param>
    public GetDssMatrixQueryValidator(DssFilterInputValidator filter)
    {
        _ = RuleFor(q => q.Filter).SetValidator(filter).OverridePropertyName(string.Empty);
        _ = RuleFor(q => q.Dimension)
            .Must(v => v is null || DssVocabulary.Dimensions.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("dimension")
            .WithMessage("The selected dimension is invalid.");
        _ = RuleFor(q => q.Limit)
            .InclusiveBetween(1, DssVocabulary.MaxRows)
            .OverridePropertyName("limit")
            .WithMessage("The limit field must be between 1 and 500.");
    }
}
