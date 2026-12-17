// <copyright file="SignalDecoder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.ManufacturingEdge.SignalMaps;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.ManufacturingEdge.Telemetry;

/// <summary>Converts a raw signal into a machine state or a number, as the mapping says.</summary>
public static class SignalDecoder
{
    private const decimal Maximum = 1_000_000_000_000_000m;
    private static readonly string[] WideTypes = ["int32", "uint32", "float32"];

    /// <summary>Reads the raw value the mapping selects.</summary>
    /// <param name="signal">The signal.</param>
    /// <param name="map">The mapping.</param>
    /// <returns>The raw value.</returns>
    public static JsonNode? Select(RawSignal signal, ManufacturingMachineSignalMap map)
    {
        ArgumentNullException.ThrowIfNull(signal);
        ArgumentNullException.ThrowIfNull(map);
        return string.Equals(map.Protocol, EdgeVocabulary.Modbus, StringComparison.Ordinal)
            ? Registers(signal.Value as JsonArray, map.DataType ?? "uint16", map.WordOrder)
            : Structured(signal.Value, map.ValuePath);
    }

    /// <summary>Converts a value to a machine state.</summary>
    /// <param name="map">The mapping.</param>
    /// <param name="raw">The raw value.</param>
    /// <returns>The state, or null when unknown.</returns>
    public static string? State(ManufacturingMachineSignalMap map, JsonNode? raw)
    {
        ArgumentNullException.ThrowIfNull(map);
        var key = Key(raw);
        if (key is null)
        {
            return null;
        }

        if (SignalStateMap.Read(map.StateMap)?.TryGetValue(key, out var mapped) == true)
        {
            return mapped;
        }

        var direct = EdgeBody.Text(raw)?.Trim().ToUpperInvariant();
        return direct is not null && EdgeVocabulary.States.Contains(direct, StringComparer.Ordinal) ? direct : null;
    }

    /// <summary>Converts a value to a scaled number.</summary>
    /// <param name="map">The mapping.</param>
    /// <param name="raw">The raw value.</param>
    /// <returns>The number, or null when it is not one.</returns>
    public static decimal? Value(ManufacturingMachineSignalMap map, JsonNode? raw)
    {
        ArgumentNullException.ThrowIfNull(map);
        if (Number(raw) is not { } number || Math.Abs(number) >= Maximum)
        {
            return null;
        }

        try
        {
            var value = Math.Round((number * map.ScaleFactor) + map.OffsetValue, 4, MidpointRounding.AwayFromZero);
            return Math.Abs(value) < Maximum ? value : null;
        }
        catch (OverflowException)
        {
            return null;
        }
    }

    private static JsonNode? Structured(JsonNode? raw, string? path) => raw is JsonObject value ? Member(value, path) : raw;

    private static JsonNode? Member(JsonObject value, string? path) =>
        string.IsNullOrEmpty(path)
            ? value["value"] ?? value
            : path.Split('.').Aggregate((JsonNode?)value, (node, step) => (node as JsonObject)?[step]);

    private static string? Key(JsonNode? raw) => EdgeBody.Text(raw)?.Trim() ?? Scalar(raw);

    private static string? Scalar(JsonNode? raw) =>
        raw?.GetValueKind() == JsonValueKind.Number ? Number(raw)?.ToString("0.############", CultureInfo.InvariantCulture) : Flag(raw);

    private static string? Flag(JsonNode? raw) =>
        raw?.GetValueKind() is JsonValueKind.True or JsonValueKind.False ? raw.ToJsonString() : null;

    private static decimal? Number(JsonNode? raw)
    {
        var kind = raw?.GetValueKind();
        if (kind is JsonValueKind.True or JsonValueKind.False)
        {
            return kind == JsonValueKind.True ? 1m : 0m;
        }

        var text = kind == JsonValueKind.Number ? raw!.ToJsonString() : EdgeBody.Text(raw);
        return decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;
    }

    private static JsonValue? Registers(JsonArray? words, string dataType, string wordOrder)
    {
        var width = WideTypes.Contains(dataType, StringComparer.Ordinal) ? 2 : 1;
        if (words is null || words.Count < width)
        {
            return null;
        }

        var values = words.Take(width).Select(w => Number(w) is { } n && n is >= 0m and <= 65535m ? (long)n : -1L).ToArray();
        if (values.Any(v => v < 0))
        {
            return null;
        }

        if (width == 1)
        {
            var word = values[0];
            return JsonValue.Create(dataType switch
            {
                "int16" => word >= 0x8000 ? word - 0x10000 : word,
                "bool" => word != 0 ? 1L : 0L,
                _ => word,
            });
        }

        var little = string.Equals(wordOrder, "little", StringComparison.Ordinal);
        var unsigned = (values[little ? 1 : 0] << 16) | values[little ? 0 : 1];
        if (string.Equals(dataType, "float32", StringComparison.Ordinal))
        {
            var single = BitConverter.Int32BitsToSingle(unchecked((int)(uint)unsigned));
            return float.IsFinite(single) ? JsonValue.Create((double)single) : null;
        }

        return JsonValue.Create(string.Equals(dataType, "int32", StringComparison.Ordinal) && unsigned >= 2_147_483_648L ? unsigned - 4_294_967_296L : unsigned);
    }
}
