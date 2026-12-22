// <copyright file="AskAssistantCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Assistant.Commands;

/// <summary>
/// Validates <see cref="AskAssistantCommand"/>.
/// </summary>
public sealed class AskAssistantCommandValidator : AbstractValidator<AskAssistantCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AskAssistantCommandValidator"/> class.
    /// </summary>
    public AskAssistantCommandValidator()
    {
        _ = RuleFor(x => x.Question)
            .NotEmpty()
            .WithMessage("The question field is required.")
            .MaximumLength(500)
            .WithMessage("The question must not exceed 500 characters.");
    }
}
