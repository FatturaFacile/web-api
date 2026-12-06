// <copyright file="DepositInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Validates <see cref="DepositInvoiceCommand"/> with the rules of Laravel "DepositInvoiceRequest".
/// </summary>
public sealed class DepositInvoiceCommandValidator : AbstractValidator<DepositInvoiceCommand>
{
    private const decimal MaxPercentage = 100m;

    /// <summary>
    /// Initializes a new instance of the <see cref="DepositInvoiceCommandValidator"/> class.
    /// </summary>
    public DepositInvoiceCommandValidator()
    {
        _ = RuleFor(c => c.Percentage.Value).NotNull().WithMessage("The percentage field is required.").OverridePropertyName("percentage");
        _ = RuleFor(c => c.Percentage.Value)
            .Must(percentage => percentage > 0m)
            .WithMessage("The percentage field must be greater than 0.")
            .When(c => c.Percentage.Value is not null)
            .OverridePropertyName("percentage");
        _ = RuleFor(c => c.Percentage.Value)
            .Must(percentage => percentage <= MaxPercentage)
            .WithMessage("The percentage field must not be greater than 100.")
            .When(c => c.Percentage.Value is > 0m)
            .OverridePropertyName("percentage");
    }
}
