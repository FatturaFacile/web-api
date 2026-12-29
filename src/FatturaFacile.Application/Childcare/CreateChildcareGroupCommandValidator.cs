// <copyright file="CreateChildcareGroupCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="CreateChildcareGroupCommand"/>.</summary>
public sealed class CreateChildcareGroupCommandValidator : AbstractValidator<CreateChildcareGroupCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateChildcareGroupCommandValidator"/> class.</summary>
    public CreateChildcareGroupCommandValidator()
    {
        _ = RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        _ = RuleFor(x => x.Capacity).InclusiveBetween(0, 1000);
    }
}
