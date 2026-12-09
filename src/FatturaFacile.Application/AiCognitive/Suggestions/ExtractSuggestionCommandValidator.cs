// <copyright file="ExtractSuggestionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.AiCognitive;
using FluentValidation;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Validates <see cref="ExtractSuggestionCommand"/> (the rules of the Laravel "ExtractCognitiveRequest").
/// </summary>
public sealed class ExtractSuggestionCommandValidator : OptionalFieldValidator<ExtractSuggestionCommand>
{
    /// <summary>The fewest characters of the text.</summary>
    public const int MinTextLength = 10;

    /// <summary>The most characters of the text.</summary>
    public const int MaxTextLength = 20000;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExtractSuggestionCommandValidator"/> class.
    /// </summary>
    public ExtractSuggestionCommandValidator()
    {
        RequiredChoice(c => c.Kind, "kind", SuggestionKinds.DraftEntities, _ => true);
        RequiredChoice(c => c.SourceType, "source_type", ExtractSuggestionCommand.SourceTypes, _ => true);
        RequiredText(c => c.Text, "text", MaxTextLength, _ => true);
        _ = RuleFor(c => c.Text.Value)
            .Must(value => value is null || value.Length >= MinTextLength)
            .WithMessage($"The text field must be at least {MinTextLength} characters.")
            .When(c => c.Text.HasValue)
            .OverridePropertyName("text");
        Text(c => c.SourceReference, "source_reference", CognitiveSuggestion.SourceReferenceMaxLength);
        Choice(c => c.Locale, "locale", ExtractSuggestionCommand.Locales);
    }
}
