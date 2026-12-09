// <copyright file="SuggestCodingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.AiCognitive;
using FluentValidation;

namespace FatturaFacile.Application.AiCognitive.Accounting;

/// <summary>
/// Validates <see cref="SuggestCodingCommand"/> (the rules of the Laravel "SuggestCodingRequest").
/// </summary>
public sealed class SuggestCodingCommandValidator : OptionalFieldValidator<SuggestCodingCommand>
{
    /// <summary>The fewest characters of the description.</summary>
    public const int MinDescriptionLength = 3;

    /// <summary>The most characters of the description.</summary>
    public const int MaxDescriptionLength = 2000;

    /// <summary>The most characters of the counterparty.</summary>
    public const int MaxCounterpartyLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="SuggestCodingCommandValidator"/> class.
    /// </summary>
    public SuggestCodingCommandValidator()
    {
        RequiredText(c => c.Description, "description", MaxDescriptionLength, _ => true);
        _ = RuleFor(c => c.Description.Value)
            .Must(value => value is null || value.Length >= MinDescriptionLength)
            .WithMessage($"The description field must be at least {MinDescriptionLength} characters.")
            .When(c => c.Description.HasValue)
            .OverridePropertyName("description");
        Text(c => c.Counterparty, "counterparty", MaxCounterpartyLength);
        RequiredChoice(c => c.SourceType, "source_type", SuggestCodingCommand.SourceTypes, _ => true);
        Text(c => c.SourceReference, "source_reference", CognitiveSuggestion.SourceReferenceMaxLength);
    }
}
