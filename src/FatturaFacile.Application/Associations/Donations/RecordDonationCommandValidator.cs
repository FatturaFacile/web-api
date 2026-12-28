// <copyright file="RecordDonationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Donations;

/// <summary>Validates <see cref="RecordDonationCommand"/>.</summary>
public sealed class RecordDonationCommandValidator : AbstractValidator<RecordDonationCommand>
{
    private static readonly string[] Kinds = ["money", "in_kind"];

    private static readonly string[] Methods = ["cash", "bank"];

    private static readonly string[] Channels = ["bank_transfer", "qr_bill", "twint", "card", "sepa_sdd", "cash"];

    /// <summary>Initializes a new instance of the <see cref="RecordDonationCommandValidator"/> class.</summary>
    /// <param name="timeProvider">The clock.</param>
    public RecordDonationCommandValidator(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        _ = RuleFor(x => x.Kind).NotNull().Must(v => v is null || Kinds.Contains(v, StringComparer.Ordinal)).WithMessage("The selected kind is not valid.").OverridePropertyName("kind");
        _ = RuleFor(x => x.Amount).NotNull().GreaterThan(0m).LessThan(1_000_000_000_000m).PrecisionScale(14, 2, ignoreTrailingZeros: true).OverridePropertyName("amount");
        _ = RuleFor(x => x.InKindDescription).NotEmpty().When(x => string.Equals(x.Kind, "in_kind", StringComparison.Ordinal)).OverridePropertyName("in_kind_description");
        _ = RuleFor(x => x.InKindDescription).MaximumLength(2000).OverridePropertyName("in_kind_description");
        _ = RuleFor(x => x.ReceivedOn)
            .NotNull()
            .Must(v => v is null || v <= DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime))
            .WithMessage("The date must not be in the future.")
            .OverridePropertyName("received_on");
        _ = RuleFor(x => x.PaymentMethod).NotNull().When(x => string.Equals(x.Kind, "money", StringComparison.Ordinal) && x.PaymentChannel is null).OverridePropertyName("payment_method");
        _ = RuleFor(x => x.PaymentMethod).Must(v => v is null || Methods.Contains(v, StringComparer.Ordinal)).WithMessage("The selected payment method is not valid.").OverridePropertyName("payment_method");
        _ = RuleFor(x => x.PaymentChannel).Must(v => v is null || Channels.Contains(v, StringComparer.Ordinal)).WithMessage("The selected payment channel is not valid.").OverridePropertyName("payment_channel");
        _ = RuleFor(x => x.Purpose).MaximumLength(500).OverridePropertyName("purpose");
    }
}
