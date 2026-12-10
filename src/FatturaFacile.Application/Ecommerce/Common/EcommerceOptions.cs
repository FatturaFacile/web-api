// <copyright file="EcommerceOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// The settings of the e-commerce integration (section "Ecommerce").
/// </summary>
public sealed class EcommerceOptions
{
    /// <summary>The name of the configuration section.</summary>
    public const string SectionName = "Ecommerce";

    /// <summary>Gets or sets the timeout of a call to a shop, in seconds.</summary>
    public int TimeoutSeconds { get; set; } = 20;

    /// <summary>Gets or sets a value indicating whether shops on private networks are allowed (local development only).</summary>
    public bool AllowPrivateNetworks { get; set; }

    /// <summary>Gets or sets how old a webhook delivery may be before it is refused, in seconds.</summary>
    public int WebhookToleranceSeconds { get; set; } = 172_800;

    /// <summary>Gets or sets how long a delivery is remembered to refuse its replay, in seconds.</summary>
    public int WebhookDedupeTtlSeconds { get; set; } = 180_000;
}
