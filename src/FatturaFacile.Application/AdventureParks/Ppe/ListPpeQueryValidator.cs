// <copyright file="ListPpeQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Validates the filters of the register.
/// </summary>
public sealed class ListPpeQueryValidator : AbstractValidator<ListPpeQuery>
{
    private const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListPpeQueryValidator"/> class.
    /// </summary>
    public ListPpeQueryValidator()
    {
        _ = RuleFor(q => q.Category)
            .Must(value => string.IsNullOrEmpty(value) || PpeCategories.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected category is invalid.")
            .OverridePropertyName("category");
        _ = RuleFor(q => q.Size)
            .Must(value => string.IsNullOrEmpty(value) || PpeSizes.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected size is invalid.")
            .OverridePropertyName("size");
        _ = RuleFor(q => q.Status)
            .Must(value => string.IsNullOrEmpty(value) || PpeStatuses.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .OverridePropertyName("status");
        _ = RuleFor(q => q.Search)
            .MaximumLength(SearchMaxLength)
            .WithMessage("The search field must not be greater than 100 characters.")
            .OverridePropertyName("search");
    }
}
