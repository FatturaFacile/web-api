// <copyright file="AlertListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Operations;

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// Listing rules of the alerts: grid columns, page size and severity ranking.
/// </summary>
public static class AlertListing
{
    /// <summary>
    /// The page size when "per_page" is missing.
    /// </summary>
    public const int DefaultPerPage = 15;

    /// <summary>
    /// The smallest page size.
    /// </summary>
    public const int MinPerPage = 5;

    /// <summary>
    /// The largest page size.
    /// </summary>
    public const int MaxPerPage = 100;

    /// <summary>
    /// Gets the grid columns (the stored attributes).
    /// </summary>
    public static GridColumnMap<Alert> Columns { get; } = new GridColumnMap<Alert>()
        .Add("id", a => a.Id)
        .Add("tenant_id", a => a.TenantId)
        .Add("alertable_type", a => a.AlertableType)
        .Add("alertable_id", a => a.AlertableId)
        .Add("created_by", a => a.CreatedBy)
        .Add("title", a => a.Title)
        .Add("message", a => a.Message)
        .Add("severity", a => a.Severity)
        .Add("starts_at", a => a.StartsAt)
        .Add("ends_at", a => a.EndsAt)
        .Add("is_active", a => a.IsActive)
        .Add("created_at", a => a.CreatedAt)
        .Add("updated_at", a => a.UpdatedAt);

    /// <summary>
    /// Resolves the page size like Laravel "min(100, max(5, (int) per_page))": leading digits are read as an integer,
    /// anything else is 0, and a missing value is 15.
    /// </summary>
    /// <param name="raw">The raw "per_page" value.</param>
    /// <returns>The page size in 5..100.</returns>
    public static int ResolvePerPage(string? raw)
    {
        if (raw is null)
        {
            return DefaultPerPage;
        }

        var text = raw.Trim();
        var sign = text.Length > 0 && text[0] == '-' ? -1 : 1;
        var digits = new string([.. text.TrimStart('-', '+').TakeWhile(char.IsAsciiDigit).Take(9)]);
        var value = digits.Length == 0 ? 0 : sign * int.Parse(digits, System.Globalization.CultureInfo.InvariantCulture);
        return Math.Clamp(value, MinPerPage, MaxPerPage);
    }

    /// <summary>
    /// Gets the sort rank of a severity: critical first, then warning, then the others.
    /// </summary>
    /// <param name="severity">The severity code.</param>
    /// <returns>0, 1 or 2.</returns>
    public static int Rank(string? severity) => severity switch
    {
        AlertSeverity.Critical => 0,
        AlertSeverity.Warning => 1,
        _ => 2,
    };
}
