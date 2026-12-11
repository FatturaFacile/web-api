// <copyright file="SubscriptionChangeTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The kinds of change a subscription version records.
/// </summary>
public static class SubscriptionChangeTypes
{
    /// <summary>The creation of the subscription.</summary>
    public const string Initial = "initial";

    /// <summary>The activation of a subscription that waited for an approval.</summary>
    public const string Activation = "activation";
}
