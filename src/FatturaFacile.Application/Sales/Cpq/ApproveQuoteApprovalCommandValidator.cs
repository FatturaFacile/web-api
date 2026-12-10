// <copyright file="ApproveQuoteApprovalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Validates <see cref="ApproveQuoteApprovalCommand"/> (Laravel "DecideQuoteApprovalRequest": the reason is optional here).
/// </summary>
public sealed class ApproveQuoteApprovalCommandValidator : AbstractValidator<ApproveQuoteApprovalCommand>
{
    /// <summary>
    /// The longest rejection reason.
    /// </summary>
    public const int ReasonMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApproveQuoteApprovalCommandValidator"/> class.
    /// </summary>
    public ApproveQuoteApprovalCommandValidator()
    {
        _ = RuleFor(c => c.RejectionReason)
            .MaximumLength(ReasonMaxLength)
            .WithMessage("The rejection reason field must not be greater than 2000 characters.")
            .OverridePropertyName("rejection_reason");
    }
}
