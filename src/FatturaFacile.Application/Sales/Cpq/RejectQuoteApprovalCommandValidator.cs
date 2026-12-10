// <copyright file="RejectQuoteApprovalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Validates <see cref="RejectQuoteApprovalCommand"/> (Laravel "DecideQuoteApprovalRequest" on the rejection route).
/// </summary>
public sealed class RejectQuoteApprovalCommandValidator : AbstractValidator<RejectQuoteApprovalCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RejectQuoteApprovalCommandValidator"/> class.
    /// </summary>
    public RejectQuoteApprovalCommandValidator()
    {
        _ = RuleFor(c => c.RejectionReason)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The rejection reason field is required.")
            .MaximumLength(ApproveQuoteApprovalCommandValidator.ReasonMaxLength)
            .WithMessage("The rejection reason field must not be greater than 2000 characters.")
            .OverridePropertyName("rejection_reason");
    }
}
