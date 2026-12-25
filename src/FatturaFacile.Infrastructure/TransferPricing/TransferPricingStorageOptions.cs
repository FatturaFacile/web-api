// <copyright file="TransferPricingStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.TransferPricing;

/// <summary>Where the files of the transfer pricing module are kept.</summary>
public sealed class TransferPricingStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "TransferPricing:Storage";

    /// <summary>Gets or sets the directory; empty uses "App_Data/transfer-pricing" beside the application.</summary>
    public string? Directory { get; set; }
}
