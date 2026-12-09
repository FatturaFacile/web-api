// <copyright file="ApproveSuggestionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Crm;
using FluentValidation;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Validates <see cref="ApproveSuggestionCommand"/> (the rules of the Laravel "ApproveAiSuggestionRequest"). The corrected payload
/// is the record, so it must be an object.
/// </summary>
public sealed class ApproveSuggestionCommandValidator : OptionalFieldValidator<ApproveSuggestionCommand>
{
    /// <summary>The most characters of the feedback.</summary>
    public const int MaxFeedbackLength = 1000;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApproveSuggestionCommandValidator"/> class.
    /// </summary>
    public ApproveSuggestionCommandValidator()
    {
        Text(c => c.Feedback, "feedback", MaxFeedbackLength);
        _ = RuleFor(c => c.EditedPayload.Value)
            .Must(value => value is null || value.Value.ValueKind == JsonValueKind.Object)
            .WithMessage("The edited payload field must be an array.")
            .When(c => c.EditedPayload.HasValue)
            .OverridePropertyName("edited_payload");
    }
}
