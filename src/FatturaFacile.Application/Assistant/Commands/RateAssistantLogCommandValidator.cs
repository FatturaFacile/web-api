// <copyright file="RateAssistantLogCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Assistant;
using FluentValidation;

namespace FatturaFacile.Application.Assistant.Commands;

/// <summary>
/// Validates <see cref="RateAssistantLogCommand"/>.
/// </summary>
public sealed class RateAssistantLogCommandValidator : AbstractValidator<RateAssistantLogCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RateAssistantLogCommandValidator"/> class.
    /// </summary>
    public RateAssistantLogCommandValidator()
    {
        _ = RuleFor(x => x.Rating)
            .NotEmpty()
            .WithMessage("The rating field is required.")
            .Must(AssistantFeedbackRatings.IsValid)
            .WithMessage("The selected rating is invalid.");

        _ = RuleFor(x => x.Comment)
            .MaximumLength(AssistantQuestionLog.FeedbackCommentMaxLength)
            .WithMessage("The comment must not exceed 1000 characters.");
    }
}
