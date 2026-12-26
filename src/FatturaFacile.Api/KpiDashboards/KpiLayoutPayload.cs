// <copyright file="KpiLayoutPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.KpiDashboards;
using FluentValidation;

namespace FatturaFacile.Api.KpiDashboards;

/// <summary>Reads the body of a saved layout.</summary>
public static class KpiLayoutPayload
{
    /// <summary>Builds the command.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveKpiLayoutCommand> ReadAsync(JsonElement body, IValidator<SaveKpiLayoutCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var widgets = reader.ReadArray(body, "widgets").Value ?? [];
        var command = new SaveKpiLayoutCommand
        {
            DashboardId = reader.ReadGuid(body, "dashboard_id"),
            Role = reader.ReadString(body, "role"),
            CustomTitle = reader.ReadString(body, "custom_title"),
            RefreshIntervalSeconds = reader.ReadInt(body, "refresh_interval_seconds"),
            ExpectedVersion = reader.ReadInt(body, "expected_version"),
            Widgets = [.. widgets.Select((item, index) => Widget(reader, item, string.Create(CultureInfo.InvariantCulture, $"widgets[{index}].")))],
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static KpiWidgetInput Widget(JsonFieldReader reader, JsonElement item, string prefix)
    {
        var rules = reader.ReadStructure(item, "threshold_rules", prefix + "threshold_rules").Value;
        return new KpiWidgetInput
        {
            KpiCode = reader.ReadString(item, "kpi_code", prefix + "kpi_code").Value,
            WidgetType = reader.ReadString(item, "widget_type", prefix + "widget_type").Value,
            DefaultTimeComparison = reader.ReadString(item, "default_time_comparison", prefix + "default_time_comparison").Value,
            X = reader.ReadInt(item, "x", prefix + "x").Value,
            Y = reader.ReadInt(item, "y", prefix + "y").Value,
            W = reader.ReadInt(item, "w", prefix + "w").Value,
            H = reader.ReadInt(item, "h", prefix + "h").Value,
            ThresholdRulesJson = rules?.GetRawText(),
        };
    }
}
