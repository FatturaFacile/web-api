// <copyright file="QueryCopilotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;
using FluentValidation;

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// Validates <see cref="QueryCopilotCommand"/> (the rules of the Laravel "CopilotQueryRequest").
/// </summary>
public sealed class QueryCopilotCommandValidator : OptionalFieldValidator<QueryCopilotCommand>
{
    /// <summary>The fewest characters of the question.</summary>
    public const int MinQuestionLength = 3;

    /// <summary>The most characters of the question.</summary>
    public const int MaxQuestionLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="QueryCopilotCommandValidator"/> class.
    /// </summary>
    public QueryCopilotCommandValidator()
    {
        RequiredText(c => c.Question, "question", MaxQuestionLength, _ => true);
        _ = RuleFor(c => c.Question.Value)
            .Must(value => value is null || value.Length >= MinQuestionLength)
            .WithMessage($"The question field must be at least {MinQuestionLength} characters.")
            .When(c => c.Question.HasValue)
            .OverridePropertyName("question");
        Choice(c => c.Mode, "mode", QueryCopilotCommand.Modes);
    }
}
