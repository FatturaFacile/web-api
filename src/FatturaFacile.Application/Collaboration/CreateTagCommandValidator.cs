// <copyright file="CreateTagCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Collaboration;
using FluentValidation;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Validates <see cref="CreateTagCommand"/>.</summary>
public sealed class CreateTagCommandValidator : AbstractValidator<CreateTagCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateTagCommandValidator"/> class.</summary>
    public CreateTagCommandValidator()
    {
        _ = RuleFor(c => c.Input.Name).NotEmpty().MaximumLength(CollabTag.NameMaxLength).OverridePropertyName("name");
        _ = RuleFor(c => c.Input.Color).Must(CollabTagColor.IsValid).WithMessage("The colour must be written as #rrggbb.").OverridePropertyName("color");
    }
}
