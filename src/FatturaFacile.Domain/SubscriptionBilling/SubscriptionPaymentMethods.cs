// <copyright file="SubscriptionPaymentMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The payment methods of a subscription.
/// </summary>
public static class SubscriptionPaymentMethods
{
    /// <summary>A SEPA direct debit.</summary>
    public const string SepaDirectDebit = "sepa_direct_debit";

    /// <summary>A bank transfer.</summary>
    public const string BankTransfer = "bank_transfer";

    /// <summary>A credit card.</summary>
    public const string CreditCard = "credit_card";

    /// <summary>A Swiss QR bill.</summary>
    public const string QrBill = "qr_bill";

    /// <summary>Cash.</summary>
    public const string Cash = "cash";

    /// <summary>Gets the accepted methods.</summary>
    public static IReadOnlyList<string> All { get; } = [SepaDirectDebit, BankTransfer, CreditCard, QrBill, Cash];
}
