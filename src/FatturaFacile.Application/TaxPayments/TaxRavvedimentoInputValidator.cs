// <copyright file="TaxRavvedimentoInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="TaxRavvedimentoInput"/>; the failures use the request field names.</summary>
public static class TaxRavvedimentoInputValidator
{
    /// <summary>Checks the input.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="input">The input.</param>
    public static void Check<T>(ValidationContext<T> context, TaxRavvedimentoInput input)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(input);
        TaxPaymentChecks.Text(context, "original_tax_code", input.OriginalTaxCode, 12, required: true);
        if (input.OriginalTaxAmount is null)
        {
            context.AddFailure("original_tax_amount", "The original tax amount field is required.");
        }

        TaxPaymentChecks.Amount(context, "original_tax_amount", input.OriginalTaxAmount, positive: true);
        if (input.OriginalDueDate is null)
        {
            context.AddFailure("original_due_date", "The original due date field is required.");
        }

        if (input.PlannedLatePaymentDate is not { } paid)
        {
            context.AddFailure("planned_late_payment_date", "The planned late payment date field is required.");
        }
        else if (input.OriginalDueDate is { } due && paid <= due)
        {
            context.AddFailure("planned_late_payment_date", "The planned late payment date must be a date after original due date.");
        }

        TaxPaymentChecks.Text(context, "entity_code", input.EntityCode, 20);
        TaxPaymentChecks.Text(context, "installment", input.Installment, 8);
        TaxPaymentChecks.Text(context, "reference_number", input.ReferenceNumber, 20);
        if (input.ReferenceYear is { Length: not 4 })
        {
            context.AddFailure("reference_year", "The reference year field must be 4 characters.");
        }
    }
}
