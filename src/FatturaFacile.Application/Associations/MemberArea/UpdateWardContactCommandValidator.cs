// <copyright file="UpdateWardContactCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Validates <see cref="UpdateWardContactCommand"/>.
/// </summary>
public sealed class UpdateWardContactCommandValidator : AbstractValidator<UpdateWardContactCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateWardContactCommandValidator"/> class.
    /// </summary>
    public UpdateWardContactCommandValidator()
    {
        _ = RuleFor(x => x.Email)
            .EmailAddress()
            .MaximumLength(255)
            .When(x => !string.IsNullOrEmpty(x.Email));

        _ = RuleFor(x => x.Phone).MaximumLength(50);

        _ = RuleFor(x => x.Address).ChildRules(address =>
        {
            _ = address.RuleFor(a => a!.Street).NotEmpty().MaximumLength(255);
            _ = address.RuleFor(a => a!.HouseNumber).MaximumLength(20);
            _ = address.RuleFor(a => a!.PostalCode).NotEmpty().MaximumLength(20);
            _ = address.RuleFor(a => a!.City).NotEmpty().MaximumLength(255);
            _ = address.RuleFor(a => a!.StateCanton).MaximumLength(50);
        }).When(x => x.Address is not null);
    }
}
