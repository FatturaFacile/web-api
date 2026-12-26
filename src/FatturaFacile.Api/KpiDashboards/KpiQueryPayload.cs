// <copyright file="KpiQueryPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Operations;
using FatturaFacile.Application.KpiDashboards;

namespace FatturaFacile.Api.KpiDashboards;

/// <summary>Reads the query string of the cockpits.</summary>
public static class KpiQueryPayload
{
    /// <summary>Reads the global filter bar.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filter.</returns>
    public static KpiFilterInput Filter(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var reader = new QueryReader(query);
        return new KpiFilterInput
        {
            Preset = reader.ReadText("preset"),
            From = reader.ReadText("from"),
            To = reader.ReadText("to"),
            Comparison = reader.ReadText("comparison"),
            CompanyIds = List(query, "company_ids"),
            CostCenterIds = List(query, "cost_center_ids"),
            Currency = reader.ReadText("currency"),
            Eliminations = reader.ReadText("include_intercompany_eliminations"),
        };
    }

    /// <summary>Reads the clicked segment of a drill-down.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The segment.</returns>
    public static KpiSegment Segment(IQueryCollection query)
    {
        var reader = new QueryReader(query);
        return new KpiSegment(
            reader.ReadText("period"),
            reader.ReadText("bucket"),
            reader.ReadText("side"),
            reader.ReadText("stage_id"),
            reader.ReadText("outcome"),
            reader.ReadText("contact_id"),
            reader.ReadText("product_id"),
            reader.ReadText("team_id"));
    }

    private static List<string> List(IQueryCollection query, string name) =>
    [

        // Repeated, bracketed and comma separated forms: the web client joins arrays with commas.
        .. query[name + "[]"].Concat(query[name])
            .SelectMany(v => (v ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)),
    ];
}
