// <copyright file="PortalPaymentMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Portal;

/// <summary>
/// Payment methods a customer can pick on the portal checkout (Laravel "PaymentMethods").
/// </summary>
public static class PortalPaymentMethods
{
    /// <summary>Credit or debit card.</summary>
    public const string Card = "card";

    /// <summary>Swiss TWINT.</summary>
    public const string Twint = "twint";

    /// <summary>SEPA Direct Debit.</summary>
    public const string Sepa = "sepa";

    /// <summary>PayPal.</summary>
    public const string Paypal = "paypal";

    /// <summary>Swiss QR-bill.</summary>
    public const string Qr = "qr";

    /// <summary>Gets all supported portal payment methods.</summary>
    public static IReadOnlyList<string> All { get; } = [Card, Twint, Sepa, Paypal, Qr];

    /// <summary>Checks whether the payment method is supported.</summary>
    /// <param name="method">The payment method.</param>
    /// <returns><see langword="true"/> when supported.</returns>
    public static bool IsSupported(string? method) =>
        method is not null && All.Contains(method, StringComparer.Ordinal);
}
