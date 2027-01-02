// <copyright file="RecordSelfBillingAcceptanceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>Validates <see cref="RecordSelfBillingAcceptanceCommand"/>.</summary>
public sealed class RecordSelfBillingAcceptanceCommandValidator : AbstractValidator<RecordSelfBillingAcceptanceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordSelfBillingAcceptanceCommandValidator"/> class.</summary>
    public RecordSelfBillingAcceptanceCommandValidator()
    {
        _ = RuleFor(c => c.SignedOn).NotNull();
        _ = RuleFor(c => c.Reference).NotEmpty().MaximumLength(100);
    }
}
