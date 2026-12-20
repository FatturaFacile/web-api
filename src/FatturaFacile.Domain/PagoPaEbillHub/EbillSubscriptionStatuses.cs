// <copyright file="EbillSubscriptionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>Whether a customer receives the eBills of a biller.</summary>
public static class EbillSubscriptionStatuses
{
    /// <summary>The customer is subscribed and can receive eBills.</summary>
    public const string Active = "active";

    /// <summary>The customer is not subscribed.</summary>
    public const string NotSubscribed = "not_subscribed";

    /// <summary>The network blocks the customer.</summary>
    public const string Blocked = "blocked";

    /// <summary>The customer has to confirm the subscription in the e-banking.</summary>
    public const string PendingConsent = "pending_consent";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Active, NotSubscribed, Blocked, PendingConsent];
}
