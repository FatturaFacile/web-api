// <copyright file="EnrolChildcareActivityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="EnrolChildcareActivityCommand"/>.</summary>
public sealed class EnrolChildcareActivityCommandValidator : AbstractValidator<EnrolChildcareActivityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="EnrolChildcareActivityCommandValidator"/> class.</summary>
    public EnrolChildcareActivityCommandValidator()
    {
        _ = RuleFor(x => x.ChildId).NotNull();
        _ = RuleFor(x => x.ValidFrom).NotNull();
        _ = RuleFor(x => x.ValidTo).Must((x, to) => to is null || x.ValidFrom is null || to >= x.ValidFrom).WithMessage("The end date may not precede the start date.");
    }
}
