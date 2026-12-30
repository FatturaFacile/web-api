// <copyright file="CheckOutChildcareChildCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="CheckOutChildcareChildCommand"/>.</summary>
public sealed class CheckOutChildcareChildCommandValidator : AbstractValidator<CheckOutChildcareChildCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CheckOutChildcareChildCommandValidator"/> class.</summary>
    public CheckOutChildcareChildCommandValidator()
    {
        _ = RuleFor(x => x.ChildId).NotNull();
        _ = RuleFor(x => x.At).Moment();
        _ = RuleFor(x => x.PickedUpBy).NotNull();
    }
}
