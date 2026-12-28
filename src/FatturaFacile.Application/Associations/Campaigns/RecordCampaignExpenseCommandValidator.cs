// <copyright file="RecordCampaignExpenseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Campaigns;

/// <summary>Validates <see cref="RecordCampaignExpenseCommand"/>.</summary>
public sealed class RecordCampaignExpenseCommandValidator : AbstractValidator<RecordCampaignExpenseCommand>
{
    private static readonly string[] PaymentMethods = ["cash", "bank"];

    /// <summary>Initializes a new instance of the <see cref="RecordCampaignExpenseCommandValidator"/> class.</summary>
    public RecordCampaignExpenseCommandValidator()
    {
        _ = RuleFor(x => x.IncurredOn).NotNull().OverridePropertyName("incurred_on");
        _ = RuleFor(x => x.Description).NotEmpty().MaximumLength(500).OverridePropertyName("description");
        _ = RuleFor(x => x.Amount).NotNull().GreaterThan(0m).LessThan(1_000_000_000_000m).PrecisionScale(14, 2, ignoreTrailingZeros: true).OverridePropertyName("amount");
        _ = RuleFor(x => x.PaymentMethod).Must(v => v is null || PaymentMethods.Contains(v, StringComparer.Ordinal)).WithMessage("The selected payment method is not valid.").OverridePropertyName("payment_method");
    }
}
