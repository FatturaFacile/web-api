// <copyright file="ReplyOmniThreadCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Validates <see cref="ReplyOmniThreadCommand"/>.</summary>
public sealed class ReplyOmniThreadCommandValidator : AbstractValidator<ReplyOmniThreadCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReplyOmniThreadCommandValidator"/> class.</summary>
    public ReplyOmniThreadCommandValidator()
    {
        _ = RuleFor(c => c.Body).NotEmpty().MaximumLength(4000).OverridePropertyName("body");
    }
}
