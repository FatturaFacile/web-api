// <copyright file="SendChildcareMessageCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="SendChildcareMessageCommand"/>.</summary>
public sealed class SendChildcareMessageCommandValidator : AbstractValidator<SendChildcareMessageCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SendChildcareMessageCommandValidator"/> class.</summary>
    public SendChildcareMessageCommandValidator()
    {
        _ = RuleFor(x => x.Body).NotEmpty().MaximumLength(5000);
    }
}
