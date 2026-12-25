// <copyright file="RecipientPaymentRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Field rules of a payment to post.</summary>
public static class RecipientPaymentRules
{
    /// <summary>Checks a payment.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="prefix">The prefix of the field names, empty or "items.N.".</param>
    /// <param name="payment">The payment.</param>
    public static void Check<T>(ValidationContext<T> context, string prefix, RecipientPaymentInput payment)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(prefix);
        ArgumentNullException.ThrowIfNull(payment);
        RecipientChecks.Required(context, prefix + "recipient_profile_id", payment.RecipientProfileId is null);
        RecipientChecks.Required(context, prefix + "gross_amount", payment.GrossAmount is null);
        RecipientChecks.Amount(context, prefix + "gross_amount", payment.GrossAmount, positive: true);
        RecipientChecks.Required(context, prefix + "payment_date", payment.PaymentDate is null);
        TaxPaymentChecks.Text(context, prefix + "document_number", payment.DocumentNumber, 60);
        TaxPaymentChecks.Text(context, prefix + "payment_reference", payment.PaymentReference, 120);
        if (payment.PerformanceDays is < 1 or > 366)
        {
            context.AddFailure(prefix + "performance_days", "The performance days field must be between 1 and 366.");
        }

        RecipientChecks.Amount(context, prefix + "acquisition_expenses", payment.AcquisitionExpenses);
        TaxPaymentChecks.Text(context, prefix + "notes", payment.Notes, 2000);
    }
}
