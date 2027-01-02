// <copyright file="DecideChangeProposalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="DecideChangeProposalCommand"/>.</summary>
public sealed class DecideChangeProposalCommandValidator : AbstractValidator<DecideChangeProposalCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DecideChangeProposalCommandValidator"/> class.</summary>
    public DecideChangeProposalCommandValidator()
    {
        _ = RuleFor(c => c.Reason).NotEmpty().When(c => !c.Approve);
        _ = RuleFor(c => c.Reason).MaximumLength(2000);
    }
}
