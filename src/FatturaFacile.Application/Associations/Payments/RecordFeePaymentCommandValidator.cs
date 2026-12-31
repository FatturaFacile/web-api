// <copyright file="RecordFeePaymentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Payments;

/// <summary>Validates <see cref="RecordFeePaymentCommand"/>.</summary>
public sealed class RecordFeePaymentCommandValidator : AbstractValidator<RecordFeePaymentCommand>
{
    private static readonly string[] Methods = ["cash", "bank_transfer", "card", "online", "cheque"];

    private static readonly string[] Kinds = ["simple", "full"];

    /// <summary>Initializes a new instance of the <see cref="RecordFeePaymentCommandValidator"/> class.</summary>
    /// <param name="timeProvider">The time provider.</param>
    public RecordFeePaymentCommandValidator(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        _ = RuleFor(x => x.Amount).NotNull().GreaterThan(0m).PrecisionScale(12, 2, ignoreTrailingZeros: true).OverridePropertyName("amount");
        _ = RuleFor(x => x.PaidOn)
            .NotNull()
            .Must(day => day is null || day <= DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime))
            .OverridePropertyName("paid_on");
        _ = RuleFor(x => x.Method).NotEmpty().Must(v => Methods.Contains(v, StringComparer.Ordinal)).OverridePropertyName("method");
        _ = RuleFor(x => x.Reference).MaximumLength(100).OverridePropertyName("reference");
        _ = RuleFor(x => x.ReceiptKind)
            .Must(v => Kinds.Contains(v, StringComparer.Ordinal))
            .When(x => x.ReceiptKind is not null)
            .OverridePropertyName("receipt_kind");
    }
}
