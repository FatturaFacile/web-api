// <copyright file="Levers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.LiquidityPlanning.Common;

/// <summary>
/// The levers of a what-if scenario (Laravel "Levers"). Every value is clamped to its range so that a scenario can never break the
/// projection; the neutral levers leave the baseline untouched.
/// </summary>
public sealed record Levers
{
    private static readonly JsonSerializerOptions StoredOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Gets the days the delayed collections slip (0 to 180).</summary>
    public int CollectionDelayDays { get; init; }

    /// <summary>Gets the share of the collections that slips, in percent (0 to 100).</summary>
    public int CollectionDelaySharePercent { get; init; } = 100;

    /// <summary>Gets the change of the inflows, in percent (-100 to 100).</summary>
    public decimal InflowChangePercent { get; init; }

    /// <summary>Gets the change of the outflows, in percent (-100 to 300).</summary>
    public decimal OutflowChangePercent { get; init; }

    /// <summary>Gets the increase of the raw material costs, in percent (0 to 300).</summary>
    public decimal RawMaterialIncreasePercent { get; init; }

    /// <summary>Gets the days the investments are brought forward (0 to 365).</summary>
    public int CapexAccelerationDays { get; init; }

    /// <summary>Gets the change of the investments, in percent (-100 to 300).</summary>
    public decimal CapexChangePercent { get; init; }

    /// <summary>Gets the amount of the additional financing.</summary>
    public decimal AdditionalFinancingAmount { get; init; }

    /// <summary>Gets the day the additional financing arrives.</summary>
    public DateOnly? AdditionalFinancingDate { get; init; }

    /// <summary>Gets a value indicating whether the levers leave the baseline untouched.</summary>
    public bool IsNeutral => this with { CollectionDelaySharePercent = 100, AdditionalFinancingDate = null } == new Levers();

    /// <summary>Builds the levers of a form, clamping every value to its range.</summary>
    /// <param name="input">The form.</param>
    /// <returns>The levers.</returns>
    public static Levers From(LeversInput? input) =>
        input is null
            ? new Levers()
            : new Levers
            {
                CollectionDelayDays = Clamp(input.CollectionDelayDays.Value, 0, 180, 0),
                CollectionDelaySharePercent = Clamp(input.CollectionDelaySharePercent.Value, 0, 100, 100),
                InflowChangePercent = Clamp(input.InflowChangePercent.Value, -100m, 100m),
                OutflowChangePercent = Clamp(input.OutflowChangePercent.Value, -100m, 300m),
                RawMaterialIncreasePercent = Clamp(input.RawMaterialIncreasePercent.Value, 0m, 300m),
                CapexAccelerationDays = Clamp(input.CapexAccelerationDays.Value, 0, 365, 0),
                CapexChangePercent = Clamp(input.CapexChangePercent.Value, -100m, 300m),
                AdditionalFinancingAmount = Clamp(input.AdditionalFinancingAmount.Value, 0m, 999_999_999_999m),
                AdditionalFinancingDate = input.AdditionalFinancingDate.Value,
            };

    /// <summary>Reads the levers a scenario stores, tolerating missing, non-numeric and out-of-range values.</summary>
    /// <param name="json">The stored JSON object.</param>
    /// <returns>The levers.</returns>
    public static Levers FromJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Levers();
        }

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
        {
            return new Levers();
        }

        var date = Text(root, "additional_financing_date");
        return new Levers
        {
            CollectionDelayDays = Clamp(Whole(root, "collection_delay_days"), 0, 180, 0),
            CollectionDelaySharePercent = Clamp(Whole(root, "collection_delay_share_percent") ?? 100, 0, 100, 100),
            InflowChangePercent = Clamp(Number(root, "inflow_change_percent"), -100m, 100m),
            OutflowChangePercent = Clamp(Number(root, "outflow_change_percent"), -100m, 300m),
            RawMaterialIncreasePercent = Clamp(Number(root, "raw_material_increase_percent"), 0m, 300m),
            CapexAccelerationDays = Clamp(Whole(root, "capex_acceleration_days"), 0, 365, 0),
            CapexChangePercent = Clamp(Number(root, "capex_change_percent"), -100m, 300m),
            AdditionalFinancingAmount = Clamp(Number(root, "additional_financing_amount"), 0m, 999_999_999_999m),
            AdditionalFinancingDate = DateOnly.TryParse(date, CultureInfo.InvariantCulture, out var parsed) ? parsed : null,
        };
    }

    /// <summary>Writes the levers the way the scenario stores them.</summary>
    /// <returns>The JSON object.</returns>
    public string ToJson() => JsonSerializer.Serialize(ToDto(), StoredOptions);

    /// <summary>Gets the levers as the API writes them.</summary>
    /// <returns>The levers.</returns>
    public LeversDto ToDto() => new()
    {
        CollectionDelayDays = CollectionDelayDays,
        CollectionDelaySharePercent = CollectionDelaySharePercent,
        InflowChangePercent = LiquidityFormat.Money(InflowChangePercent),
        OutflowChangePercent = LiquidityFormat.Money(OutflowChangePercent),
        RawMaterialIncreasePercent = LiquidityFormat.Money(RawMaterialIncreasePercent),
        CapexAccelerationDays = CapexAccelerationDays,
        CapexChangePercent = LiquidityFormat.Money(CapexChangePercent),
        AdditionalFinancingAmount = LiquidityFormat.Money(AdditionalFinancingAmount),
        AdditionalFinancingDate = AdditionalFinancingDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
    };

    private static int Clamp(int? value, int min, int max, int fallback) => Math.Clamp(value ?? fallback, min, max);

    private static decimal Clamp(decimal? value, decimal min, decimal max) =>
        Math.Round(Math.Clamp(value ?? 0m, min, max), 2, MidpointRounding.AwayFromZero);

    private static string? Text(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static decimal? Number(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var value))
        {
            return null;
        }

        var text = value.ValueKind is JsonValueKind.Number or JsonValueKind.String ? value.ToString().Trim() : null;
        return text is not null && decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
    }

    private static int? Whole(JsonElement root, string name) =>
        Number(root, name) is { } number ? (int)Math.Clamp(Math.Truncate(number), int.MinValue, int.MaxValue) : null;
}
