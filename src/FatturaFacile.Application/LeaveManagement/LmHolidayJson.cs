// <copyright file="LmHolidayJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Reads the holidays and working days stored with a holiday calendar.</summary>
public static class LmHolidayJson
{
    private static readonly JsonSerializerOptions SnakeCase = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Gets the working days of a calendar without any.</summary>
    public static IReadOnlyList<string> DefaultWorkingDays { get; } = ["MON", "TUE", "WED", "THU", "FRI"];

    /// <summary>Reads the stored holidays; an unreadable value is an empty list.</summary>
    /// <param name="json">The stored JSON array.</param>
    /// <returns>The holidays.</returns>
    public static IReadOnlyList<LmHolidayEntryDto> Holidays(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind != JsonValueKind.Array)
            {
                return [];
            }

            List<LmHolidayEntryDto> entries = [];
            var root = document.RootElement;
            for (var index = 0; index < root.GetArrayLength(); index++)
            {
                var item = root[index];
                if (item.ValueKind == JsonValueKind.Object && Text(item, "date") is { Length: > 0 } date)
                {
                    entries.Add(new LmHolidayEntryDto
                    {
                        Date = date,
                        Name = Text(item, "name") ?? string.Empty,
                        Scope = Text(item, "scope") ?? "custom",
                        IsSunday = Flag(item, "is_sunday"),
                        IsHalfDay = Flag(item, "is_half_day"),
                        PaidCompensationApplicable = Flag(item, "paid_compensation_applicable"),
                    });
                }
            }

            return entries;
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>Reads the stored working days; a calendar without any works from Monday to Friday.</summary>
    /// <param name="json">The stored JSON array.</param>
    /// <returns>The working days.</returns>
    public static IReadOnlyList<string> WorkingDays(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return DefaultWorkingDays;
        }

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) is { } days ? days : DefaultWorkingDays;
        }
        catch (JsonException)
        {
            return DefaultWorkingDays;
        }
    }

    /// <summary>Writes holidays as the JSON array a calendar stores.</summary>
    /// <param name="entries">The holidays.</param>
    /// <returns>The JSON array.</returns>
    public static string Serialize(IEnumerable<LmHolidayEntryDto> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        return JsonSerializer.Serialize(entries, SnakeCase);
    }

    /// <summary>Writes working days as the JSON array a calendar stores.</summary>
    /// <param name="days">The working days.</param>
    /// <returns>The JSON array.</returns>
    public static string SerializeWorkingDays(IEnumerable<string> days)
    {
        ArgumentNullException.ThrowIfNull(days);
        return JsonSerializer.Serialize(days);
    }

    private static string? Text(JsonElement item, string name) =>
        item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static bool Flag(JsonElement item, string name) =>
        item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.True;
}
