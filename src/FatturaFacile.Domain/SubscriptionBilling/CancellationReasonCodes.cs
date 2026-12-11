// <copyright file="CancellationReasonCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The codes of the reason why a subscription is cancelled.
/// </summary>
public static class CancellationReasonCodes
{
    /// <summary>Any other reason.</summary>
    public const string Other = "other";

    /// <summary>The unpaid invoices of the dunning.</summary>
    public const string NonPayment = "non_payment";

    /// <summary>Gets the codes a request may state.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        "too_expensive",
        "missing_features",
        "switched_competitor",
        "unused",
        "customer_service",
        "technical_issues",
        "business_closed",
        NonPayment,
        Other,
    ];
}
