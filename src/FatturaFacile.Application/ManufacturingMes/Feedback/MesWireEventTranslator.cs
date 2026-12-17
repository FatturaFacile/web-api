// <copyright file="MesWireEventTranslator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.ManufacturingEdge.Telemetry;

namespace FatturaFacile.Application.ManufacturingMes.Feedback;

/// <summary>Turns the outbox messages of the MES Core into feedback events.</summary>
public static class MesWireEventTranslator
{
    /// <summary>Translates a message.</summary>
    /// <param name="wire">The message.</param>
    /// <param name="tenantId">The company of the signing key.</param>
    /// <returns>The event, or null when the shape is not supported.</returns>
    public static JsonObject? Translate(JsonObject wire, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(wire);
        var type = EdgeBody.Text(wire["type"]) ?? string.Empty;
        var payload = wire["payload"] as JsonObject ?? [];
        var occurred = Unix(wire["occurred_at"]);
        var result = new JsonObject
        {
            ["event_id"] = Copy(wire["id"]),
            ["idempotency_key"] = Copy(wire["dedupe_key"]),
            ["event_type"] = type,
            ["schema_version"] = 1,
            ["tenant_id"] = tenantId.ToString("D"),
            ["machine_id"] = Copy(payload["machine_id"]),
            ["occurred_at"] = Copy(wire["occurred_at"]),
        };
        switch (type)
        {
            case "OeeShiftClosed":
                Snapshot(result, "Shift", EdgeBody.Text(payload["shift_ref"]), occurred, Copy(payload["policy_version"]), payload["end"], Oee(payload["oee"]));
                break;
            case "OeeSnapshotRevised":
                return Revised(result, payload, occurred);
            case "OeeOrderCompleted":
                result["production_order_operation_id"] = Operation(payload);
                Snapshot(result, "Order", EdgeBody.Text(payload["run_id"]), occurred, 0, payload["ended_at"], Counts(Count(payload["total"]) - Count(payload["scrap"]), Count(payload["scrap"])));
                break;
            case "ProductionCountCheckpoint":
                result["production_order_operation_id"] = Operation(payload);
                result["as_of_event_time"] = Copy(payload["at"]);
                result["metrics"] = Counts(Count(payload["good"]), Count(payload["total"]) - Count(payload["good"]));
                break;
            case "MachineAlarmRaised":
                result["as_of_event_time"] = Copy(payload["raised_at"]);
                break;
            default:
                // Unknown types are refused by the validation of the event.
                break;
        }

        return result;
    }

    private static JsonObject? Revised(JsonObject result, JsonObject payload, long occurred)
    {
        if (payload["window_start"] is null || payload["window_end"] is null)
        {
            var operation = Operation(payload);
            if (operation is null || payload["run_id"] is null || payload["total"] is null || payload["scrap_total"] is null)
            {
                return null;
            }

            result["production_order_operation_id"] = operation;
            Snapshot(result, "Order", EdgeBody.Text(payload["run_id"]), occurred, 0, payload["at"], Counts(Count(payload["total"]) - Count(payload["scrap_total"]), Count(payload["scrap_total"])));
            return result;
        }

        var key = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"w:{Unix(payload["window_start"])}:{Unix(payload["window_end"])}");
        Snapshot(result, "Shift", key, occurred, Copy(payload["policy_version"]), payload["window_end"], Oee(payload["oee"]));
        return result;
    }

    private static void Snapshot(JsonObject result, string scope, string? key, long revision, JsonNode? policy, JsonNode? asOf, JsonObject metrics)
    {
        var scopeKey = key ?? string.Empty;
        result["scope"] = scope;
        result["scope_key"] = scopeKey.Length > 64 ? scopeKey[..64] : scopeKey;
        result["revision"] = revision;
        result["policy_version"] = policy;
        result["as_of_event_time"] = Copy(asOf);
        result["metrics"] = metrics;
    }

    private static JsonNode? Copy(JsonNode? node) => node?.DeepClone();

    private static JsonObject Counts(long good, long scrap) => new() { ["good_count"] = Math.Max(good, 0), ["scrap_count"] = Math.Max(scrap, 0) };

    private static long Count(JsonNode? node) => MesFeedbackProcessor.WholeNumber(node) ?? 0;

    private static JsonObject Oee(JsonNode? node)
    {
        if (node is not JsonObject oee)
        {
            return [];
        }

        var copy = (JsonObject)oee.DeepClone();
        if (!copy.ContainsKey("scrap_count"))
        {
            copy["scrap_count"] = Math.Max(Count(oee["total_count"]) - Count(oee["good_count"]), 0);
        }

        return copy;
    }

    private static JsonNode? Operation(JsonObject payload)
    {
        var reference = EdgeBody.Text(payload["production_order_operation_id"] ?? payload["work_order_ref"]);
        return Guid.TryParse(reference, out var id) ? JsonValue.Create(id.ToString("D")) : null;
    }

    private static long Unix(JsonNode? node) =>
        EdgeBody.Instant(node) is { } instant ? new DateTimeOffset(instant, TimeSpan.Zero).ToUnixTimeSeconds() : 0;
}
