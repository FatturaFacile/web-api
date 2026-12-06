// <copyright file="PortalPaymentProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// The accepted codes of the Laravel enum behind "PortalPaymentProviders".
/// </summary>
public static class PortalPaymentProviders
{
    /// <summary>
    /// The code "stripe".
    /// </summary>
    public const string Stripe = "stripe";

    /// <summary>
    /// The code "twint".
    /// </summary>
    public const string Twint = "twint";

    /// <summary>
    /// The code "sepa_dd".
    /// </summary>
    public const string SepaDd = "sepa_dd";

    /// <summary>
    /// The code "qr_bill".
    /// </summary>
    public const string QrBill = "qr_bill";

    /// <summary>
    /// Gets every accepted code.
    /// </summary>
    public static IReadOnlyList<string> Values { get; } = [Stripe, Twint, SepaDd, QrBill];
}
