// <copyright file="CancelDonationReceiptCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Donations;

/// <summary>Validates <see cref="CancelDonationReceiptCommand"/>.</summary>
public sealed class CancelDonationReceiptCommandValidator : AbstractValidator<CancelDonationReceiptCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CancelDonationReceiptCommandValidator"/> class.</summary>
    public CancelDonationReceiptCommandValidator()
    {
        _ = RuleFor(x => x.Reason).NotEmpty().MaximumLength(500).OverridePropertyName("reason");
    }
}
