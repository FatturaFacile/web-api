// <copyright file="ApiKeyOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations;

/// <summary>Request limits of the API keys (section "ApiKeys").</summary>
public sealed class ApiKeyOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "ApiKeys";

    /// <summary>Gets or sets the requests per minute of one key.</summary>
    public int RateLimitPerMinute { get; set; } = 120;

    /// <summary>Gets or sets the requests per minute of all the keys of a tenant together.</summary>
    public int TenantRateLimitPerMinute { get; set; } = 600;
}
