// <copyright file="QuotingTspOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Common;

/// <summary>
/// The settings of the trust service provider of the advanced and qualified signatures (Laravel "quoting.tsp").
/// </summary>
public sealed class QuotingTspOptions
{
    /// <summary>Gets or sets the name of the provider.</summary>
    public string Provider { get; set; } = "tsp";

    /// <summary>Gets or sets the secret that authenticates the callbacks of the provider (HMAC-SHA256 of the raw body).</summary>
    public string WebhookSecret { get; set; } = string.Empty;

    /// <summary>Gets or sets the address of the signing ceremony the customer is sent to; empty when not configured.</summary>
    public string CeremonyUrl { get; set; } = string.Empty;
}
