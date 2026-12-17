// <copyright file="MesFeedbackEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.ManufacturingEdge.Telemetry;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.ManufacturingMes.Feedback;

/// <summary>A validated feedback event.</summary>
/// <param name="EventId">The event.</param>
/// <param name="EventType">The type.</param>
/// <param name="MachineId">The machine.</param>
/// <param name="OperationId">The production order operation.</param>
/// <param name="Snapshot">The snapshot to store, if the event carries one.</param>
public sealed record MesFeedbackEvent(Guid EventId, string EventType, Guid MachineId, Guid? OperationId, ManufacturingMesOeeSnapshot? Snapshot)
{
    /// <summary>The scope of the piece count checkpoints.</summary>
    public const string CountScope = "Count";

    private const string Checkpoint = "ProductionCountCheckpoint";
    private const string Alarm = "MachineAlarmRaised";
    private static readonly string[] SnapshotEvents = ["OeeShiftClosed", "OeeOrderCompleted", "OeeSnapshotRevised"];
    private static readonly string[] SnapshotScopes = ["Shift", "Order"];

    /// <summary>Validates an event.</summary>
    /// <param name="item">The event.</param>
    /// <param name="tenantId">The company of the signing key.</param>
    /// <returns>The event, or why it is refused.</returns>
    public static (MesFeedbackEvent? Event, MesEventProblemDto? Problem) Read(JsonObject item, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(item);
        var type = EdgeBody.Text(item["event_type"]) ?? string.Empty;
        var isSnapshot = SnapshotEvents.Contains(type, StringComparer.Ordinal);
        var isAlarm = string.Equals(type, Alarm, StringComparison.Ordinal);
        var isCheckpoint = string.Equals(type, Checkpoint, StringComparison.Ordinal);
        var isKnown = isSnapshot || isAlarm || isCheckpoint;
        var version = MesFeedbackProcessor.WholeNumber(item["schema_version"]);
        if (!isKnown || !HasEnvelope(item) || version is not >= 1)
        {
            return Refuse(422, "mes.event.invalid", "The event is not valid.");
        }

        if (version > 1)
        {
            return Refuse(422, "mes.event.unsupported_schema", "The schema version of the event is not supported.");
        }

        if (Id(item["tenant_id"]) != tenantId)
        {
            return Refuse(403, "mes.tenant.forbidden", "The event belongs to another tenant than the signing key.");
        }

        var machineId = Id(item["machine_id"])!.Value;
        var operationId = Id(item["production_order_operation_id"]);
        var snapshot = isSnapshot ? ReadSnapshot(item, machineId, operationId) : null;
        if (isCheckpoint)
        {
            snapshot = ReadCheckpoint(item, machineId, operationId);
        }

        return snapshot is not null || isAlarm
            ? (new MesFeedbackEvent(Id(item["event_id"])!.Value, type, machineId, operationId, snapshot), null)
            : Refuse(422, "mes.event.invalid", "The snapshot or the counts are not valid.");
    }

    private static bool HasEnvelope(JsonObject item)
    {
        string[] identifiers = ["event_id", "machine_id", "tenant_id"];
        string[] instants = ["as_of_event_time", "occurred_at"];
        return identifiers.All(name => Id(item[name]) is not null)
            && instants.All(name => EdgeBody.Instant(item[name]) is not null)
            && EdgeBody.Text(item["idempotency_key"]) is { Length: > 0 and <= 255 };
    }

    private static Guid? Id(JsonNode? node) => Guid.TryParse(EdgeBody.Text(node), out var id) ? id : null;

    private static (MesFeedbackEvent? Event, MesEventProblemDto? Problem) Refuse(int status, string code, string detail) =>
        (null, new MesEventProblemDto(status, code, detail));

    private static ManufacturingMesOeeSnapshot? ReadSnapshot(JsonObject item, Guid machineId, Guid? operationId)
    {
        var scope = EdgeBody.Text(item["scope"]) ?? string.Empty;
        var key = EdgeBody.Text(item["scope_key"]);
        var revision = MesFeedbackProcessor.WholeNumber(item["revision"]);
        var policy = MesFeedbackProcessor.WholeNumber(item["policy_version"]);
        var keyed = SnapshotScopes.Contains(scope, StringComparer.Ordinal) && key is { Length: > 0 and <= 64 };
        var versioned = revision is >= 1 && policy is >= 0 and <= int.MaxValue;
        var linked = operationId is not null || string.Equals(scope, "Shift", StringComparison.Ordinal);
        var complete = keyed && versioned && linked;
        return complete && item["metrics"] is JsonObject metrics
            ? new ManufacturingMesOeeSnapshot
            {
                MachineId = machineId,
                ProductionOrderOperationId = operationId,
                Scope = scope,
                ScopeKey = key!,
                Revision = revision!.Value,
                PolicyVersion = (int)policy!.Value,
                Metrics = metrics.ToJsonString(),
                AsOfEventTime = EdgeBody.Instant(item["as_of_event_time"])!.Value,
            }
            : null;
    }

    private static ManufacturingMesOeeSnapshot? ReadCheckpoint(JsonObject item, Guid machineId, Guid? operationId) =>
        operationId is { } operation && item["metrics"] is JsonObject metrics ? Checkpointed(item, machineId, operation, metrics) : null;

    private static ManufacturingMesOeeSnapshot Checkpointed(JsonObject item, Guid machineId, Guid operation, JsonObject metrics)
    {
        var asOf = EdgeBody.Instant(item["as_of_event_time"])!.Value;
        return new ManufacturingMesOeeSnapshot
        {
            MachineId = machineId,
            ProductionOrderOperationId = operation,
            Scope = CountScope,
            ScopeKey = operation.ToString("D"),
            Revision = new DateTimeOffset(asOf, TimeSpan.Zero).ToUnixTimeMilliseconds(),
            Metrics = metrics.ToJsonString(),
            AsOfEventTime = asOf,
        };
    }
}
