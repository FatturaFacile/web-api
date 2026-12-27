// <copyright file="SiemQueries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Siem;

namespace FatturaFacile.Api.Siem;

/// <summary>Reads the query strings of the SIEM lists.</summary>
public static class SiemQueries
{
    /// <summary>The access log filter.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListAccessLogsQuery AccessLogs(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new(
            Value(query, "from"),
            Value(query, "to"),
            Value(query, "event_type"),
            Value(query, "user_id"),
            Value(query, "ip_address"),
            Value(query, "country_code"),
            Value(query, "client_platform"),
            Value(query, "sysadmin_only"),
            Value(query, "anomaly"),
            Value(query, "anomalies_only"),
            Paging(query));
    }

    /// <summary>The journal filter.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListJournalQuery Journal(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new(Value(query, "from"), Value(query, "to"), Value(query, "entity_type"), Value(query, "actor_user_id"), Value(query, "action"), Paging(query));
    }

    /// <summary>The session filter.</summary>
    /// <param name="query">The query string.</param>
    /// <param name="mineOnly">Whether only the own sessions are listed.</param>
    /// <returns>The query.</returns>
    public static ListSiemSessionsQuery Sessions(IQueryCollection query, bool mineOnly)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new(mineOnly, Value(query, "user_id"), Value(query, "client_platform"), Value(query, "ip_address"), Value(query, "status"), Paging(query));
    }

    /// <summary>The technical error filter.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListTechnicalErrorsQuery TechnicalErrors(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new(
            Value(query, "trace_id"), Value(query, "service_component"), Value(query, "severity"), Value(query, "from"), Value(query, "to"), Value(query, "bucket"), Paging(query));
    }

    private static string? Value(IQueryCollection query, string key) => query[key].ToString() is { Length: > 0 } value ? value : null;

    private static SiemPaging Paging(IQueryCollection query) => new(Value(query, "page"), Value(query, "per_page"));
}
