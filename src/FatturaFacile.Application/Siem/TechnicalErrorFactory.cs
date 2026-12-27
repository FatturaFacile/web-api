// <copyright file="TechnicalErrorFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.Siem;

namespace FatturaFacile.Application.Siem;

/// <summary>Turns reported errors into sanitized records.</summary>
public static class TechnicalErrorFactory
{
    /// <summary>The longest stored message.</summary>
    public const int MaxMessageLength = 2000;

    /// <summary>The longest stored stack trace.</summary>
    public const int MaxStackLength = 20_000;

    /// <summary>Builds a record.</summary>
    /// <param name="entry">The reported error.</param>
    /// <param name="tenantId">The tenant, if signed in.</param>
    /// <param name="now">The time of reception (UTC).</param>
    /// <returns>The record, without secrets or personal identifiers.</returns>
    public static TechnicalErrorLog Create(TelemetryEntry entry, Guid? tenantId, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new TechnicalErrorLog
        {
            TenantId = tenantId,
            TraceId = Hex(entry.TraceId, 32),
            SpanId = Hex(entry.SpanId, 16),
            ServiceComponent = entry.ServiceComponent ?? ServiceComponents.CoreApiLaravel,
            Severity = entry.Severity ?? ErrorSeverities.Error,
            ExceptionClass = SiemClient.Truncate(entry.ExceptionClass, 255),
            Message = Clean(entry.Message, MaxMessageLength) ?? string.Empty,
            StackTraceSanitized = Clean(entry.StackTrace, MaxStackLength),
            RequestRoute = Clean(entry.RequestRoute, 255),
            HttpStatusCode = entry.HttpStatusCode,
            ContextJson = entry.Context is { ValueKind: JsonValueKind.Object or JsonValueKind.Array } context ? Scrub(JsonNode.Parse(context.GetRawText()))?.ToJsonString() : null,
            OccurredAt = Occurred(entry.OccurredAt, now),
        };
    }

    private static string? Clean(string? value, int length) =>
        string.IsNullOrEmpty(value) ? null : SiemClient.Truncate(TelemetryRedactor.Redact(value), length);

    private static string? Hex(string? value, int length) =>
        value?.Length == length && IsIdentifier(value) ? value.ToLowerInvariant() : null;

    private static bool IsIdentifier(string value) => value.All(char.IsAsciiHexDigit) && value.Any(c => c != '0');

    private static DateTime Occurred(string? value, DateTime now) =>
        // A client clock cannot date an error in the future or long ago.
        SiemDates.Parse(value, endOfDay: false) is { } moment && IsPlausible(moment, now) ? moment : now;

    private static bool IsPlausible(DateTime moment, DateTime now) => moment <= now.AddMinutes(5) && moment >= now.AddDays(-7);

    private static JsonNode? Scrub(JsonNode? node) => node switch
    {
        null => null,
        JsonObject map => new JsonObject(map.Select(pair => KeyValuePair.Create(
            pair.Key,
            TelemetryRedactor.IsSensitiveKey(pair.Key) ? JsonValue.Create(TelemetryRedactor.Mask) : Scrub(pair.Value)))),
        JsonArray list => new JsonArray([.. list.Select(Scrub)]),
        JsonValue value when value.TryGetValue<string>(out var text) => JsonValue.Create(TelemetryRedactor.Redact(text)),
        _ => node.DeepClone(),
    };
}
