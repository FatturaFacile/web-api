// <copyright file="CorsSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Hosting;

/// <summary>
/// CORS settings (section "Cors"): the SPA origins allowed to send credentialed requests.
/// </summary>
public sealed class CorsSettings
{
    /// <summary>
    /// The configuration section name.
    /// </summary>
    public const string SectionName = "Cors";

    /// <summary>
    /// The name of the CORS policy of the SPA.
    /// </summary>
    public const string PolicyName = "spa";

    /// <summary>
    /// Gets the request headers the SPA may send.
    /// </summary>
    public static IReadOnlyList<string> AllowedHeaders { get; } =
    [
        "Accept", "Authorization", "Content-Type", "Idempotency-Key", "X-Active-Branch-Id", "X-Branch-Id", "X-Company-Id", "X-Correlation-Id",
        "X-Device-Id", "X-Family-Token", "X-Language-Code", "X-Proposal-Session", "X-Requested-With", "X-SignalR-User-Agent", "X-Tenant-Id", "X-User-Id", "X-XSRF-TOKEN",
    ];

    /// <summary>
    /// Gets the response headers the SPA may read.
    /// </summary>
    public static IReadOnlyList<string> ExposedHeaders { get; } =
    [
        "Content-Disposition", "Idempotent-Replayed", "Location", "Retry-After", "X-Correlation-Id", "X-Mobile-Wipe", "api-supported-versions",
    ];

    /// <summary>
    /// Gets or sets the explicit allowed origins (wildcards are not allowed with credentials).
    /// </summary>
    public IList<string> AllowedOrigins { get; set; } = [];
}
