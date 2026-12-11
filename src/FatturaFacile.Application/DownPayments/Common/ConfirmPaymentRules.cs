// <copyright file="ConfirmPaymentRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DownPayments;
using FluentValidation.Results;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The field rules of the confirmation of a payment, shared by deposits and pro-forma requests (Laravel "ConfirmPaymentRequest").
/// </summary>
public static class ConfirmPaymentRules
{
    private const int ReferenceMaxLength = 100;

    private const int MethodMaxLength = 4;

    /// <summary>Checks the fields that need no lookup.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="paidAt">The day the money came in.</param>
    /// <param name="reference">The reference of the payment.</param>
    /// <param name="paymentMethod">The payment method code.</param>
    /// <param name="paymentAccount">The account the money moves on.</param>
    public static void Check(ICollection<ValidationFailure> failures, Optional<DateOnly?> paidAt, Optional<string?> reference, Optional<string?> paymentMethod, Optional<string?> paymentAccount)
    {
        _ = ContractRules.Filled(failures, "paid_at", paidAt, Presence.Required);
        ContractRules.Text(failures, "reference", reference, Presence.Optional, ReferenceMaxLength);
        ContractRules.Text(failures, "payment_method", paymentMethod, Presence.Optional, MethodMaxLength);
        ContractRules.OneOf(failures, "payment_account", paymentAccount, Presence.Optional, PaymentAccounts.All);
    }

    /// <summary>Checks that the payment is not dated in the future.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="paidAt">The day the money came in.</param>
    /// <param name="today">Today on the calendar of the company.</param>
    public static void NotInTheFuture(ICollection<ValidationFailure> failures, Optional<DateOnly?> paidAt, DateOnly today)
    {
        if (paidAt.Value is { } day && day > today)
        {
            ContractRules.Add(failures, "paid_at", "The paid at field must be a date before or equal to today.");
        }
    }
}
