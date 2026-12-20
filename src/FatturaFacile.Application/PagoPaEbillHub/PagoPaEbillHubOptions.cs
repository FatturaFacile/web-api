// <copyright file="PagoPaEbillHubOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>The settings of the PagoPA and eBill hub.</summary>
public sealed class PagoPaEbillHubOptions
{
    /// <summary>The name of the configuration section.</summary>
    public const string SectionName = "PagoPaEbillHub";

    /// <summary>Gets or sets how many hours the answer of the network about a customer is trusted before it is asked again.</summary>
    public int LookupCacheHours { get; set; } = 24;
}
