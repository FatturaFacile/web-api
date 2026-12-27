// <copyright file="ReplyConversationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="ReplyConversationCommand"/>.</summary>
public sealed class ReplyConversationCommandValidator : AbstractValidator<ReplyConversationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReplyConversationCommandValidator"/> class.</summary>
    public ReplyConversationCommandValidator()
    {
        _ = RuleFor(c => c.Input.Body).Must(v => InboundMessageRules.IsText(v, InboundMessageRules.MaxBodyLength))
            .OverridePropertyName("body").WithMessage("The text is required, at most 20000 characters.");
    }
}
