// <copyright file="PostRecipientPaymentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates <see cref="PostRecipientPaymentCommand"/>.</summary>
public sealed class PostRecipientPaymentCommandValidator : AbstractValidator<PostRecipientPaymentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="PostRecipientPaymentCommandValidator"/> class.</summary>
    public PostRecipientPaymentCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => RecipientPaymentRules.Check(context, string.Empty, command.Payment));
    }
}
