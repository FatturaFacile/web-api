// <copyright file="DecideReimbursementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>The rules of a decision.</summary>
public sealed class DecideReimbursementCommandValidator : AbstractValidator<DecideReimbursementCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DecideReimbursementCommandValidator"/> class.</summary>
    public DecideReimbursementCommandValidator()
    {
        _ = RuleFor(x => x.Approved).NotNull().OverridePropertyName("approved");
        _ = RuleFor(x => x.Reason).NotEmpty().When(x => x.Approved == false).OverridePropertyName("reason");
        _ = RuleFor(x => x.Reason).MaximumLength(500).OverridePropertyName("reason");
    }
}
