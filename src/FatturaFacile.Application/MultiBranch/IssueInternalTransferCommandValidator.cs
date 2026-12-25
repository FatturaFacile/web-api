// <copyright file="IssueInternalTransferCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Validates the presence and size of the fields of <see cref="IssueInternalTransferCommand"/>; the business rules are checked by the handler.</summary>
public sealed class IssueInternalTransferCommandValidator : AbstractValidator<IssueInternalTransferCommand>
{
    private const decimal MaximumAmount = 9_999_999_999_999.99m;

    /// <summary>Initializes a new instance of the <see cref="IssueInternalTransferCommandValidator"/> class.</summary>
    public IssueInternalTransferCommandValidator()
    {
        _ = RuleFor(c => c.FromActivityId).NotNull().OverridePropertyName("from_activity_id").WithMessage("The from activity id field is required.");
        _ = RuleFor(c => c.ToActivityId).NotNull().OverridePropertyName("to_activity_id").WithMessage("The to activity id field is required.");
        _ = RuleFor(c => c.TransferDate).NotNull().OverridePropertyName("transfer_date").WithMessage("The transfer date field is required.");
        _ = RuleFor(c => c.TaxableAmount).NotNull().OverridePropertyName("taxable_amount").WithMessage("The taxable amount field is required.");
        _ = RuleFor(c => c.TaxableAmount).LessThanOrEqualTo(MaximumAmount).OverridePropertyName("taxable_amount");
        _ = RuleFor(c => c.VatRate).NotNull().OverridePropertyName("vat_rate").WithMessage("The vat rate field is required.");
        _ = RuleFor(c => c.Description).NotEmpty().OverridePropertyName("description").WithMessage("The description field is required.");
        _ = RuleFor(c => c.Description).MaximumLength(255).OverridePropertyName("description");
    }
}
