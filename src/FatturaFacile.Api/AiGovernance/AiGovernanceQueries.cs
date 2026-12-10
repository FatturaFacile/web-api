// <copyright file="AiGovernanceQueries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.AuditLogs;

namespace FatturaFacile.Api.AiGovernance;

/// <summary>
/// Reads the query string of the AI governance routes.
/// </summary>
public static class AiGovernanceQueries
{
    /// <summary>Reads the filters of the register from the query string.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters; an absent or blank filter is null.</returns>
    public static AuditLogFilter Filter(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new AuditLogFilter(
            Value(query, "status"),
            Value(query, "hitl_status"),
            Value(query, "feature_code"),
            Value(query, "data_sensitivity_class"),
            Value(query, "provider_used"),
            Value(query, "user_id"),
            Value(query, "requires_hitl"),
            Value(query, "from"),
            Value(query, "to"),
            Value(query, "q"));
    }

    /// <summary>Reads one value of the query string.</summary>
    /// <param name="query">The query string.</param>
    /// <param name="name">The name of the value.</param>
    /// <returns>The value, or null when it is absent or blank.</returns>
    public static string? Value(IQueryCollection query, string name)
    {
        ArgumentNullException.ThrowIfNull(query);
        return query.TryGetValue(name, out var values) && !string.IsNullOrWhiteSpace(values.ToString()) ? values.ToString() : null;
    }
}
