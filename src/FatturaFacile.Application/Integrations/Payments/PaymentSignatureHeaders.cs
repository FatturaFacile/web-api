// <copyright file="PaymentSignatureHeaders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>The signature headers of the providers.</summary>
public static class PaymentSignatureHeaders
{
    /// <summary>The header of Stripe.</summary>
    public const string Stripe = "Stripe-Signature";
}
