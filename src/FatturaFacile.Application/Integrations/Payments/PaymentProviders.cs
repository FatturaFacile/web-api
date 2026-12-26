// <copyright file="PaymentProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>The names of the payment providers.</summary>
public static class PaymentProviders
{
    /// <summary>The stand-in without a provider, for development and tests only.</summary>
    public const string Local = "local";

    /// <summary>Stripe Checkout.</summary>
    public const string Stripe = "stripe";
}
