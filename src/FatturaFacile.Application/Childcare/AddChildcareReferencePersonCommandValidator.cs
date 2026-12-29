// <copyright file="AddChildcareReferencePersonCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="AddChildcareReferencePersonCommand"/>.</summary>
public sealed class AddChildcareReferencePersonCommandValidator : AbstractValidator<AddChildcareReferencePersonCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddChildcareReferencePersonCommandValidator"/> class.</summary>
    public AddChildcareReferencePersonCommandValidator()
    {
        _ = RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        _ = RuleFor(x => x.Phone).MaximumLength(40);
        _ = RuleFor(x => x.Email).EmailAddress().MaximumLength(180).When(x => !string.IsNullOrEmpty(x.Email));
        _ = RuleFor(x => x.Relationship).NotEmpty()
            .Must(v => v is null || ChildcareVocabulary.Relationships.Contains(v, StringComparer.Ordinal)).WithMessage("The selected relationship is invalid.");
        _ = RuleFor(x => x.IsGuardian).NotNull();
        _ = RuleFor(x => x.CanPickUp).NotNull();
    }
}
