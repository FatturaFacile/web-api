// <copyright file="ListSrmScorecardsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// Validates <see cref="ListSrmScorecardsQuery"/> (Laravel "SrmScorecardsRequest").
/// </summary>
public sealed class ListSrmScorecardsQueryValidator : ProcurementPeriodValidator<ListSrmScorecardsQuery>
{
    /// <summary>
    /// The maximum length of the search text.
    /// </summary>
    public const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListSrmScorecardsQueryValidator"/> class.
    /// </summary>
    public ListSrmScorecardsQueryValidator()
        : base(q => q.Period)
    {
        _ = RuleFor(q => q.Search)
            .Must(text => text!.Length <= SearchMaxLength)
            .WithMessage("The search field must not be greater than 100 characters.")
            .When(q => q.Search is not null)
            .OverridePropertyName("search");
        _ = RuleFor(q => q.Tier)
            .Must(text => SrmScorecardListing.Tiers.Contains(text!, StringComparer.Ordinal))
            .WithMessage("The selected tier is invalid.")
            .When(q => !string.IsNullOrWhiteSpace(q.Tier))
            .OverridePropertyName("tier");
        _ = RuleFor(q => q.Sort)
            .Must(text => SrmScorecardListing.SortFields.Contains(text!, StringComparer.Ordinal))
            .WithMessage("The selected sort is invalid.")
            .When(q => !string.IsNullOrWhiteSpace(q.Sort))
            .OverridePropertyName("sort");
        _ = RuleFor(q => q.Direction)
            .Must(text => string.Equals(text, "asc", StringComparison.Ordinal) || string.Equals(text, "desc", StringComparison.Ordinal))
            .WithMessage("The selected direction is invalid.")
            .When(q => !string.IsNullOrWhiteSpace(q.Direction))
            .OverridePropertyName("direction");
        _ = RuleFor(q => q.Page)
            .Must(text => ProcurementInputs.WholeNumber(text) is not null)
            .WithMessage("The page field must be an integer.")
            .When(q => !string.IsNullOrWhiteSpace(q.Page))
            .OverridePropertyName("page");
        _ = RuleFor(q => q.Page)
            .Must(text => ProcurementInputs.WholeNumber(text) >= 1)
            .WithMessage("The page field must be at least 1.")
            .When(q => ProcurementInputs.WholeNumber(q.Page) is not null)
            .OverridePropertyName("page");
        _ = RuleFor(q => q.PerPage)
            .Must(text => ProcurementInputs.WholeNumber(text) is not null)
            .WithMessage("The per page field must be an integer.")
            .When(q => !string.IsNullOrWhiteSpace(q.PerPage))
            .OverridePropertyName("per_page");
        _ = RuleFor(q => q.PerPage)
            .Must(text => ProcurementInputs.WholeNumber(text) >= 1)
            .WithMessage("The per page field must be at least 1.")
            .When(q => ProcurementInputs.WholeNumber(q.PerPage) is not null)
            .OverridePropertyName("per_page");
        _ = RuleFor(q => q.PerPage)
            .Must(text => ProcurementInputs.WholeNumber(text) <= SrmScorecardListing.MaxPerPage)
            .WithMessage("The per page field must not be greater than 100.")
            .When(q => ProcurementInputs.WholeNumber(q.PerPage) is not null)
            .OverridePropertyName("per_page");
    }
}
