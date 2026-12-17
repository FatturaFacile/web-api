// <copyright file="MesFeedbackProcessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.ManufacturingEdge.Telemetry;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ManufacturingMes.Feedback;

/// <summary>Applies one event: each is saved on its own, together with its inbox entry.</summary>
/// <param name="inbox">The processed events.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="machines">The machines.</param>
/// <param name="operations">The order operations.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MesFeedbackProcessor(
    IRepository<ManufacturingMesInboxEntry> inbox,
    IRepository<ManufacturingMesOeeSnapshot> snapshots,
    IRepository<ManufacturingMachine> machines,
    IRepository<ProductionOrderOperation> operations,
    IUnitOfWork unitOfWork)
{
    /// <summary>Reads a whole number.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The number, or null.</returns>
    public static long? WholeNumber(JsonNode? node) =>
        node is JsonValue value && value.GetValueKind() == JsonValueKind.Number && long.TryParse(value.ToJsonString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : null;

    /// <summary>Processes one event.</summary>
    /// <param name="item">The event.</param>
    /// <param name="tenantId">The company of the signing key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<MesEventResultDto> ProcessAsync(JsonObject item, Guid tenantId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return ProcessCoreAsync(item, tenantId, cancellationToken);
    }

    private static MesEventResultDto Reject(string? id, string code, string detail) =>
        new(id, MesEventStatuses.Rejected, new MesEventProblemDto(422, code, detail));

    private async Task<MesEventResultDto> ProcessCoreAsync(JsonObject item, Guid tenantId, CancellationToken cancellationToken)
    {
        var id = EdgeBody.Text(item["event_id"]);
        var (parsed, refusal) = MesFeedbackEvent.Read(item, tenantId);
        if (parsed is null)
        {
            return new MesEventResultDto(id, MesEventStatuses.Rejected, refusal);
        }

        var machineId = parsed.MachineId;
        if (!await machines.AnyAsync(m => m.Id == machineId, cancellationToken).ConfigureAwait(false))
        {
            return Reject(id, "mes.machine.unknown", "The machine does not exist.");
        }

        if (parsed.OperationId is { } wanted && !await operations.AnyAsync(o => o.Id == wanted, cancellationToken).ConfigureAwait(false))
        {
            return Reject(id, "mes.operation.unknown", "The production order operation does not exist.");
        }

        var eventId = parsed.EventId;
        if (await inbox.AnyAsync(e => e.EventId == eventId, cancellationToken).ConfigureAwait(false))
        {
            return new MesEventResultDto(id, MesEventStatuses.Duplicate);
        }

        await inbox.AddAsync(new ManufacturingMesInboxEntry { EventId = eventId, EventType = parsed.EventType }, cancellationToken).ConfigureAwait(false);
        var status = MesEventStatuses.Applied;
        if (parsed.Snapshot is { } sample && !await StoreAsync(sample, cancellationToken).ConfigureAwait(false) && !string.Equals(sample.Scope, MesFeedbackEvent.CountScope, StringComparison.Ordinal))
        {
            // An older count checkpoint is accepted without replacing newer counts; an older OEE snapshot is stale.
            status = MesEventStatuses.Stale;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new MesEventResultDto(id, status);
    }

    private async Task<bool> StoreAsync(ManufacturingMesOeeSnapshot sample, CancellationToken cancellationToken)
    {
        var (machineId, scope, key) = (sample.MachineId, sample.Scope, sample.ScopeKey);
        var stored = (await snapshots.ListAsync(s => s.MachineId == machineId && s.Scope == scope && s.ScopeKey == key, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (stored is null)
        {
            await snapshots.AddAsync(sample, cancellationToken).ConfigureAwait(false);
            return true;
        }

        if (stored.Revision >= sample.Revision)
        {
            return false;
        }

        stored.ProductionOrderOperationId = sample.ProductionOrderOperationId;
        stored.Revision = sample.Revision;
        stored.PolicyVersion = sample.PolicyVersion;
        stored.Metrics = sample.Metrics;
        stored.AsOfEventTime = sample.AsOfEventTime;
        snapshots.Update(stored);
        return true;
    }
}
