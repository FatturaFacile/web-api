// <copyright file="ListSuggestionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;
using FluentValidation;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Validates <see cref="ListSuggestionsQuery"/> (the rules of the Laravel "AiListRequest": status, kind and priority are known values).
/// </summary>
public sealed class ListSuggestionsQueryValidator : AbstractValidator<ListSuggestionsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListSuggestionsQueryValidator"/> class.
    /// </summary>
    public ListSuggestionsQueryValidator()
    {
        _ = RuleFor(q => q.Status)
            .Must(SuggestionStatuses.IsKnown)
            .WithMessage("The selected status is invalid.")
            .When(q => q.Status is not null)
            .OverridePropertyName("status");
        _ = RuleFor(q => q.Kind)
            .Must(SuggestionKinds.IsKnown)
            .WithMessage("The selected kind is invalid.")
            .When(q => q.Kind is not null)
            .OverridePropertyName("kind");
        _ = RuleFor(q => q.Priority)
            .Must(SuggestionPriorities.IsKnown)
            .WithMessage("The selected priority is invalid.")
            .When(q => q.Priority is not null)
            .OverridePropertyName("priority");
    }
}
