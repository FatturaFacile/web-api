// <copyright file="ListRmaSourcesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.RmaEngine;
using FluentValidation;

namespace FatturaFacile.Application.RmaEngine.Eligibility;

/// <summary>
/// Validates <see cref="ListRmaSourcesQuery"/>.
/// </summary>
public sealed class ListRmaSourcesQueryValidator : AbstractValidator<ListRmaSourcesQuery>
{
    /// <summary>The longest search term.</summary>
    public const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListRmaSourcesQueryValidator"/> class.
    /// </summary>
    public ListRmaSourcesQueryValidator()
    {
        _ = RuleFor(q => q.CustomerId)
            .Must(value => Guid.TryParse(value, out _)).When(q => !string.IsNullOrWhiteSpace(q.CustomerId))
            .WithMessage("The customer id field must be a valid UUID.");
        _ = RuleFor(q => q.LegalEntityId)
            .Must(value => Guid.TryParse(value, out _)).When(q => !string.IsNullOrWhiteSpace(q.LegalEntityId))
            .WithMessage("The legal entity id field must be a valid UUID.");
        _ = RuleFor(q => q.Type)
            .Must(value => RmaEngineSourceTypes.All.Contains(value, StringComparer.Ordinal)).When(q => !string.IsNullOrWhiteSpace(q.Type))
            .WithMessage("The selected type is invalid.");
        _ = RuleFor(q => q.Search)
            .MaximumLength(SearchMaxLength).WithMessage("The search field must not be greater than 100 characters.");
    }
}
