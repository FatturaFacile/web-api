// <copyright file="SendChildcareFamilyMessageCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="SendChildcareFamilyMessageCommand"/>.</summary>
public sealed class SendChildcareFamilyMessageCommandValidator : AbstractValidator<SendChildcareFamilyMessageCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SendChildcareFamilyMessageCommandValidator"/> class.</summary>
    public SendChildcareFamilyMessageCommandValidator()
    {
        _ = RuleFor(x => x.ChildId).NotEmpty();
        _ = RuleFor(x => x.Body).NotEmpty().MaximumLength(5000);
    }
}
