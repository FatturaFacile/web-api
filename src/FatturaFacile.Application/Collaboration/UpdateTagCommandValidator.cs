// <copyright file="UpdateTagCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Collaboration;
using FluentValidation;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Validates <see cref="UpdateTagCommand"/>.</summary>
public sealed class UpdateTagCommandValidator : AbstractValidator<UpdateTagCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateTagCommandValidator"/> class.</summary>
    public UpdateTagCommandValidator()
    {
        _ = RuleFor(c => c.Input.Name).NotEmpty().MaximumLength(CollabTag.NameMaxLength).OverridePropertyName("name").When(c => c.Input.NameSent);
        _ = RuleFor(c => c.Input.Color).Must(CollabTagColor.IsValid).WithMessage("The colour must be written as #rrggbb.").OverridePropertyName("color");
    }
}
