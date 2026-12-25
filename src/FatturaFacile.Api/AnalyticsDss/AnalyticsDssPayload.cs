// <copyright file="AnalyticsDssPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AnalyticsDss;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Api.AnalyticsDss;

/// <summary>Reads the filter, scenario and export options of a request.</summary>
public static class AnalyticsDssPayload
{
    /// <summary>The filter of a query string; lists are sent with a bracket suffix.</summary>
    /// <param name="query">The query.</param>
    /// <returns>The raw filter.</returns>
    public static DssFilterInput Filter(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var reader = new QueryReader(query);
        return new DssFilterInput
        {
            LegalEntityIds = List(query, "legal_entity_ids"),
            CostCenterIds = List(query, "cost_center_ids"),
            Currency = reader.ReadText("currency"),
            PeriodPreset = reader.ReadText("period_preset"),
            DateFrom = reader.ReadText("date_from"),
            DateTo = reader.ReadText("date_to"),
            ComparisonBaseline = reader.ReadText("comparison_baseline"),
            AsOf = reader.ReadText("as_of"),
        };
    }

    /// <summary>The simulation of a JSON body.</summary>
    /// <param name="body">The body.</param>
    /// <returns>The query.</returns>
    public static SimulateDssScenarioQuery Simulation(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var filter = Filter(reader, body);
        var structure = reader.ReadStructure(body, "scenario").Value;
        var scenario = structure is { } values ? Scenario(reader, values) : null;
        ThrowOnTypeErrors(reader);
        return new SimulateDssScenarioQuery(filter, scenario);
    }

    /// <summary>The board pack export of a JSON body.</summary>
    /// <param name="body">The body.</param>
    /// <returns>The query.</returns>
    public static ExportDssBoardPackQuery Export(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var query = new ExportDssBoardPackQuery(Filter(reader, body), reader.ReadString(body, "format").Value, reader.ReadString(body, "locale").Value);
        ThrowOnTypeErrors(reader);
        return query;
    }

    private static DssScenarioInput Scenario(JsonFieldReader reader, JsonElement values) => new()
    {
        PricePct = Number(reader, values, "price_pct"),
        CogsPct = Number(reader, values, "cogs_pct"),
        OpexPct = Number(reader, values, "opex_pct"),
        DsoDaysDelta = Number(reader, values, "dso_days_delta"),
        FxShiftPct = Number(reader, values, "fx_shift_pct"),
        FteDelta = Number(reader, values, "fte_delta"),
    };

    private static DssFilterInput Filter(JsonFieldReader reader, JsonElement body) => new()
    {
        LegalEntityIds = reader.ReadStringList(body, "legal_entity_ids").Value ?? [],
        CostCenterIds = reader.ReadStringList(body, "cost_center_ids").Value ?? [],
        Currency = reader.ReadString(body, "currency").Value,
        PeriodPreset = reader.ReadString(body, "period_preset").Value,
        DateFrom = reader.ReadString(body, "date_from").Value,
        DateTo = reader.ReadString(body, "date_to").Value,
        ComparisonBaseline = reader.ReadString(body, "comparison_baseline").Value,
        AsOf = reader.ReadString(body, "as_of").Value,
    };

    private static decimal? Number(JsonFieldReader reader, JsonElement scenario, string name) =>
        reader.ReadDecimal(scenario, name, "scenario." + name).Value;

    private static List<string> List(IQueryCollection query, string name) =>
        [.. query[name + "[]"].Concat(query[name]).Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => v!.Trim())];

    private static void ThrowOnTypeErrors(JsonFieldReader reader)
    {
        if (reader.TypeErrors.Count > 0)
        {
            throw new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(reader.TypeErrors, StringComparer.Ordinal));
        }
    }
}
