// <copyright file="RecordInvoicePaymentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Validates <see cref="RecordInvoicePaymentCommand"/> with the rules of Laravel "StorePaymentRequest".
/// </summary>
public sealed partial class RecordInvoicePaymentCommandValidator : OptionalFieldValidator<RecordInvoicePaymentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordInvoicePaymentCommandValidator"/> class.
    /// </summary>
    public RecordInvoicePaymentCommandValidator()
    {
        _ = RuleFor(c => c.Amount.Value).NotNull().WithMessage("The amount field is required.").OverridePropertyName("amount");
        _ = RuleFor(c => c.Amount.Value)
            .Must(amount => amount > 0m)
            .WithMessage("The amount field must be greater than 0.")
            .When(c => c.Amount.Value is not null)
            .OverridePropertyName("amount");
        _ = RuleFor(c => c.PaidAt.Value).NotNull().WithMessage("The paid at field is required.").OverridePropertyName("paid_at");
        _ = RuleFor(c => c.PaymentMethod.Value)
            .Must(method => MethodPattern.IsMatch(method!))
            .WithMessage("The payment method field format is invalid.")
            .When(c => c.PaymentMethod.Value is not null)
            .OverridePropertyName("payment_method");
        Text(c => c.Reference, "reference", InvoicePayment.ReferenceMaxLength);
        Text(c => c.Notes, "notes", InvoicePayment.NotesMaxLength);
    }

    [GeneratedRegex("^MP(0[1-9]|1[0-9]|2[0-3])$", RegexOptions.ExplicitCapture | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MethodPattern { get; }
}
