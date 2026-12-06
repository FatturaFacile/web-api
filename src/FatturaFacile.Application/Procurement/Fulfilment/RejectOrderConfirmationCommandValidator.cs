// <copyright file="RejectOrderConfirmationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Validates the rejection of a supplier confirmation (Laravel "RejectPurchaseOrderConfirmationRequest").
/// </summary>
public sealed class RejectOrderConfirmationCommandValidator : AbstractValidator<RejectOrderConfirmationCommand>
{
    /// <summary>
    /// The minimum length of the reason.
    /// </summary>
    public const int ReasonMinLength = 3;

    /// <summary>
    /// The maximum length of the reason.
    /// </summary>
    public const int ReasonMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="RejectOrderConfirmationCommandValidator"/> class.
    /// </summary>
    public RejectOrderConfirmationCommandValidator()
    {
        _ = RuleFor(c => c.Reason)
            .NotEmpty()
            .WithMessage("The reason field is required.")
            .OverridePropertyName("reason");
        _ = RuleFor(c => c.Reason)
            .MinimumLength(ReasonMinLength)
            .WithMessage("The reason field must be at least 3 characters.")
            .MaximumLength(ReasonMaxLength)
            .WithMessage("The reason field must not be greater than 2000 characters.")
            .When(c => !string.IsNullOrEmpty(c.Reason))
            .OverridePropertyName("reason");
    }
}
