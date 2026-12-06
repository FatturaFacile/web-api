// <copyright file="BillDownPaymentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Validates <see cref="BillDownPaymentCommand"/>: exactly one of the percentage and the amount, within their bounds, and the
/// overrides.
/// </summary>
public sealed class BillDownPaymentCommandValidator : AbstractValidator<BillDownPaymentCommand>
{
    private const decimal MaxPercentage = 100m;

    /// <summary>
    /// Initializes a new instance of the <see cref="BillDownPaymentCommandValidator"/> class.
    /// </summary>
    public BillDownPaymentCommandValidator()
    {
        this.AddOverrideRules(c => c.Overrides);
        _ = RuleFor(c => c).Custom(CheckExclusive);
        _ = RuleFor(c => c.Percentage.Value)
            .Must(percentage => percentage > 0m)
            .WithMessage("The percentage field must be greater than 0.")
            .When(c => c.Percentage.Value is not null)
            .OverridePropertyName("percentage");
        _ = RuleFor(c => c.Percentage.Value)
            .Must(percentage => percentage <= MaxPercentage)
            .WithMessage("The percentage field must not be greater than 100.")
            .When(c => c.Percentage.Value > 0m)
            .OverridePropertyName("percentage");
        _ = RuleFor(c => c.Amount.Value)
            .Must(amount => amount > 0m)
            .WithMessage("The amount field must be greater than 0.")
            .When(c => c.Amount.Value is not null)
            .OverridePropertyName("amount");
        _ = RuleFor(c => c.Amount.Value)
            .Must(amount => decimal.Round(amount!.Value, 2, MidpointRounding.AwayFromZero) == amount)
            .WithMessage("The amount field must have no more than 2 decimal places.")
            .When(c => c.Amount.Value is not null)
            .OverridePropertyName("amount");
    }

    private static void CheckExclusive(BillDownPaymentCommand command, ValidationContext<BillDownPaymentCommand> context)
    {
        var hasPercentage = command.Percentage.Value is not null;
        var hasAmount = command.Amount.Value is not null;
        if (hasPercentage == hasAmount)
        {
            context.AddFailure("percentage", hasPercentage ? "The percentage field prohibits amount from being present." : "The percentage field is required when amount is not present.");
            context.AddFailure("amount", hasAmount ? "The amount field prohibits percentage from being present." : "The amount field is required when percentage is not present.");
        }
    }
}
