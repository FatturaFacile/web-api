// <copyright file="ConvertCpqQuoteToInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quoting.Conversion;

/// <summary>
/// Validates <see cref="ConvertCpqQuoteToInvoiceCommand"/> (Laravel "ConvertQuoteRequest").
/// </summary>
public sealed class ConvertCpqQuoteToInvoiceCommandValidator : AbstractValidator<ConvertCpqQuoteToInvoiceCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConvertCpqQuoteToInvoiceCommandValidator"/> class.
    /// </summary>
    public ConvertCpqQuoteToInvoiceCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.Amount(failures, "down_payment_percent", command.DownPaymentPercent, Presence.Optional, 0m, 100m, minExclusive: true);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
