// <copyright file="AuditLogFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// The filters of the register, shared by the list and the export (Laravel "AuditLogQuery"): status, hitl_status, feature_code,
/// data_sensitivity_class, provider_used, user_id, requires_hitl, from, to and q. An empty filter is ignored.
/// </summary>
/// <param name="Status">The outcome.</param>
/// <param name="HitlStatus">The review state.</param>
/// <param name="FeatureCode">The feature.</param>
/// <param name="DataSensitivityClass">The sensitivity class.</param>
/// <param name="ProviderUsed">The provider.</param>
/// <param name="UserId">The user, a UUID.</param>
/// <param name="RequiresHitl">Whether a review was required: "true", "false", "1" or "0".</param>
/// <param name="From">The first day, "yyyy-MM-dd" or a date and time.</param>
/// <param name="To">The last day, "yyyy-MM-dd" or a date and time.</param>
/// <param name="Q">A part of the correlation identifier.</param>
public sealed record AuditLogFilter(
    string? Status = null,
    string? HitlStatus = null,
    string? FeatureCode = null,
    string? DataSensitivityClass = null,
    string? ProviderUsed = null,
    string? UserId = null,
    string? RequiresHitl = null,
    string? From = null,
    string? To = null,
    string? Q = null)
{
    /// <summary>Parses a flag.</summary>
    /// <param name="text">The text.</param>
    /// <param name="value">The flag.</param>
    /// <returns>True when the text is a flag.</returns>
    public static bool TryParseFlag(string? text, out bool value)
    {
        value = string.Equals(text, "true", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "1", StringComparison.Ordinal);
        return value || string.Equals(text, "false", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "0", StringComparison.Ordinal);
    }

    /// <summary>Parses a day or a date and time as UTC.</summary>
    /// <param name="text">The text.</param>
    /// <param name="moment">The moment.</param>
    /// <returns>True when the text is a date.</returns>
    public static bool TryParseMoment(string? text, out DateTime moment) =>
        DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out moment);

    /// <summary>Narrows a query of the register.</summary>
    /// <param name="query">The query.</param>
    /// <returns>The query with the filters applied.</returns>
    public IQueryable<AiAuditLog> Apply(IQueryable<AiAuditLog> query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var narrowed = query;
        if (!string.IsNullOrWhiteSpace(Status))
        {
            narrowed = narrowed.Where(l => l.Status == Status);
        }

        if (!string.IsNullOrWhiteSpace(HitlStatus))
        {
            narrowed = narrowed.Where(l => l.HitlStatus == HitlStatus);
        }

        if (!string.IsNullOrWhiteSpace(FeatureCode))
        {
            narrowed = narrowed.Where(l => l.FeatureCode == FeatureCode);
        }

        if (!string.IsNullOrWhiteSpace(DataSensitivityClass))
        {
            narrowed = narrowed.Where(l => l.DataSensitivityClass == DataSensitivityClass);
        }

        if (!string.IsNullOrWhiteSpace(ProviderUsed))
        {
            narrowed = narrowed.Where(l => l.ProviderUsed == ProviderUsed);
        }

        if (Guid.TryParse(UserId, out var user))
        {
            narrowed = narrowed.Where(l => l.UserId == user);
        }

        if (TryParseFlag(RequiresHitl, out var requires) && !string.IsNullOrWhiteSpace(RequiresHitl))
        {
            narrowed = narrowed.Where(l => l.RequiresHitl == requires);
        }

        if (TryParseMoment(From, out var from))
        {
            narrowed = narrowed.Where(l => l.CreatedAt >= from);
        }

        if (TryParseMoment(To, out var to))
        {
            var until = to.TimeOfDay == TimeSpan.Zero ? to.AddDays(1) : to.AddSeconds(1);
            narrowed = narrowed.Where(l => l.CreatedAt < until);
        }

        if (!string.IsNullOrWhiteSpace(Q))
        {
            var part = Q;
            narrowed = narrowed.Where(l => l.CorrelationId.Contains(part));
        }

        return narrowed;
    }
}
