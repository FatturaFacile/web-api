// <copyright file="ReportClickTargets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.Tracking;

/// <summary>
/// The pages of the web application a tracked report link may lead to, so the tracking redirect cannot be abused as an open
/// redirect.
/// </summary>
public static class ReportClickTargets
{
    /// <summary>The page a link falls back to.</summary>
    public const string Fallback = "/dashboard";

    private static readonly string[] AllowedPrefixes =
    [
        "/dashboard",
        "/sales/invoices",
        "/settings/notifications",
        "/crm",
        "/inventory",
        "/field-service",
        "/appointments",
    ];

    /// <summary>Reduces a requested target to an allowed path of the application.</summary>
    /// <param name="target">The requested target.</param>
    /// <returns>The target when it is an allowed path, else the dashboard.</returns>
    public static string Sanitize(string? target)
    {
        var trimmed = target?.Trim() ?? string.Empty;
        var external = trimmed.Length == 0
            || trimmed.StartsWith("http://", StringComparison.Ordinal)
            || trimmed.StartsWith("https://", StringComparison.Ordinal)
            || trimmed.StartsWith("//", StringComparison.Ordinal);
        var allowed = !external
            && AllowedPrefixes.Any(prefix => string.Equals(trimmed, prefix, StringComparison.Ordinal) || trimmed.StartsWith(prefix + "/", StringComparison.Ordinal));
        return allowed ? trimmed : Fallback;
    }
}
