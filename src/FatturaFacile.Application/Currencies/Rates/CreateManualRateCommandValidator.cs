// <copyright file="CreateManualRateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Settings;
using FluentValidation;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>Validates a manual rate.</summary>
public sealed class CreateManualRateCommandValidator : AbstractValidator<CreateManualRateCommand>
{
    private const decimal MaxRate = 9_999_999_999.999999m;

    private const int MaxReason = 500;

    private const int MaxReference = 80;

    /// <summary>Initializes a new instance of the <see cref="CreateManualRateCommandValidator"/> class.</summary>
    public CreateManualRateCommandValidator()
    {
        _ = RuleFor(c => c.Base).Must(RateQueryRules.IsCurrency).WithMessage("The base must be a three letter currency code.").OverridePropertyName("base");
        _ = RuleFor(c => c.Quote)
            .Must(RateQueryRules.IsCurrency).WithMessage("The quote must be a three letter currency code.")
            .Must((c, quote) => !string.Equals(c.Base?.Trim(), quote?.Trim(), StringComparison.OrdinalIgnoreCase)).WithMessage("The quote and base must be different.")
            .OverridePropertyName("quote");
        _ = RuleFor(c => c.Rate)
            .NotNull().WithMessage("The rate field is required.")
            .GreaterThan(0m)
            .LessThanOrEqualTo(MaxRate)
            .Must(r => r is null || Math.Round(r.Value, ExchangeRate.RateDecimals, MidpointRounding.AwayFromZero) == r.Value).WithMessage("The rate has at most six decimals.")
            .OverridePropertyName("rate");
        _ = RuleFor(c => c.ValidOn).NotNull().WithMessage("The valid on field is required.").OverridePropertyName("valid_on");
        _ = RuleFor(c => c.RateType).RateTypeValue().OverridePropertyName("rate_type");
        _ = RuleFor(c => c.Reason)
            .NotEmpty().When(c => string.Equals(c.RateType, ExchangeRateTypes.Contract, StringComparison.Ordinal)).WithMessage("A contract rate needs a reason.")
            .MaximumLength(MaxReason)
            .OverridePropertyName("reason");
        _ = RuleFor(c => c.ContractReference).MaximumLength(MaxReference).OverridePropertyName("contract_reference");
    }
}
