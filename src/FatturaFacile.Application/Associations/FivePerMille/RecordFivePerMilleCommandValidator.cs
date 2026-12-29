// <copyright file="RecordFivePerMilleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>Validates <see cref="RecordFivePerMilleCommand"/>.</summary>
public sealed class RecordFivePerMilleCommandValidator : AbstractValidator<RecordFivePerMilleCommand>
{
    private static readonly string[] Methods = ["cash", "bank"];

    /// <summary>Initializes a new instance of the <see cref="RecordFivePerMilleCommandValidator"/> class.</summary>
    public RecordFivePerMilleCommandValidator()
    {
        _ = RuleFor(x => x.ReferenceYear).NotEmpty().MaximumLength(20).OverridePropertyName("reference_year");
        _ = RuleFor(x => x.ReceivedOn).NotNull().OverridePropertyName("received_on");
        _ = RuleFor(x => x.Amount).NotNull().GreaterThan(0m).PrecisionScale(14, 2, ignoreTrailingZeros: true).OverridePropertyName("amount");
        _ = RuleFor(x => x.PaymentMethod)
            .Must(v => Methods.Contains(v, StringComparer.Ordinal))
            .When(x => x.PaymentMethod is not null)
            .OverridePropertyName("payment_method");
        _ = RuleFor(x => x.Notes).MaximumLength(2000).OverridePropertyName("notes");
    }
}
