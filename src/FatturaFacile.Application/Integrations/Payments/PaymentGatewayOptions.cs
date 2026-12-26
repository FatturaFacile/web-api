// <copyright file="PaymentGatewayOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>Settings of the online payments (section "Payments").</summary>
public sealed class PaymentGatewayOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "Payments";

    /// <summary>Gets or sets a value indicating whether the local stand-in may be used; set by the host from its environment only.</summary>
    public bool AllowLocalProvider { get; set; }
}
