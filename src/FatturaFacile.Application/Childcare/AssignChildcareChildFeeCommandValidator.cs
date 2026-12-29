// <copyright file="AssignChildcareChildFeeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="AssignChildcareChildFeeCommand"/>.</summary>
public sealed class AssignChildcareChildFeeCommandValidator : AbstractValidator<AssignChildcareChildFeeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignChildcareChildFeeCommandValidator"/> class.</summary>
    public AssignChildcareChildFeeCommandValidator()
    {
        _ = RuleFor(x => x.FeePlanId).NotNull();
        _ = RuleFor(x => x.ValidFrom).NotNull();
        _ = RuleFor(x => x.ValidTo).Must((x, to) => to is null || x.ValidFrom is null || to >= x.ValidFrom).WithMessage("The end date may not precede the start date.");
    }
}
