// <copyright file="RejectSuggestionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Validates <see cref="RejectSuggestionCommand"/> (the rules of the Laravel "RejectAiSuggestionRequest").
/// </summary>
public sealed class RejectSuggestionCommandValidator : OptionalFieldValidator<RejectSuggestionCommand>
{
    /// <summary>The fewest characters of the reason.</summary>
    public const int MinReasonLength = 3;

    /// <summary>The most characters of the reason.</summary>
    public const int MaxReasonLength = 1000;

    /// <summary>
    /// Initializes a new instance of the <see cref="RejectSuggestionCommandValidator"/> class.
    /// </summary>
    public RejectSuggestionCommandValidator()
    {
        RequiredText(c => c.Reason, "reason", MaxReasonLength, _ => true);
        _ = RuleFor(c => c.Reason.Value)
            .Must(value => value is null || value.Length >= MinReasonLength)
            .WithMessage($"The reason field must be at least {MinReasonLength} characters.")
            .When(c => c.Reason.IsFilled())
            .OverridePropertyName("reason");
    }
}
