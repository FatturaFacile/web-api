// <copyright file="ConvertPurchaseSuggestionsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Procurement.Suggestions;

/// <summary>
/// Validates <see cref="ConvertPurchaseSuggestionsCommand"/>: at least one suggestion is given.
/// </summary>
public sealed class ConvertPurchaseSuggestionsCommandValidator : AbstractValidator<ConvertPurchaseSuggestionsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConvertPurchaseSuggestionsCommandValidator"/> class.
    /// </summary>
    public ConvertPurchaseSuggestionsCommandValidator()
    {
        _ = RuleFor(c => c.SuggestionIds)
            .Must(ids => ids is { Count: > 0 })
            .WithMessage("The suggestion ids field is required.")
            .OverridePropertyName("suggestion_ids");
    }
}
