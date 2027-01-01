// <copyright file="CompanyRegistryOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.SupplierMaster;

/// <summary>The settings of the public company registries.</summary>
public sealed class CompanyRegistryOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "SupplierMaster:Registries";

    /// <summary>Gets or sets the Zefix address.</summary>
    public Uri ZefixBaseUrl { get; set; } = new("https://www.zefix.admin.ch/ZefixPublicREST/api/v1/");

    /// <summary>Gets or sets the Zefix user; without it Zefix is unavailable.</summary>
    public string? ZefixUsername { get; set; }

    /// <summary>Gets or sets the Zefix password.</summary>
    public string? ZefixPassword { get; set; }

    /// <summary>Gets or sets the VIES address.</summary>
    public Uri ViesBaseUrl { get; set; } = new("https://ec.europa.eu/taxation_customs/vies/rest-api/");

    /// <summary>Gets or sets the timeout in seconds.</summary>
    public int TimeoutSeconds { get; set; } = 8;
}
