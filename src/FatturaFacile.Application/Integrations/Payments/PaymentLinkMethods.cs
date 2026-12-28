// <copyright file="PaymentLinkMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>The payment methods a payer can pick (Laravel "PaymentMethods").</summary>
public static class PaymentLinkMethods
{
    /// <summary>Card.</summary>
    public const string Card = "card";

    /// <summary>TWINT.</summary>
    public const string Twint = "twint";

    /// <summary>SEPA direct debit.</summary>
    public const string Sepa = "sepa";

    /// <summary>PayPal.</summary>
    public const string Paypal = "paypal";

    /// <summary>QR payment.</summary>
    public const string Qr = "qr";

    /// <summary>Gets every method.</summary>
    public static IReadOnlyList<string> All { get; } = [Card, Twint, Sepa, Paypal, Qr];
}
