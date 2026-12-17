// <copyright file="IngestTelemetryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingEdge.Telemetry;

/// <summary>Stores the state events of an authenticated gateway.</summary>
/// <param name="authenticator">The authenticator.</param>
/// <param name="recorder">The recorder.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IngestTelemetryCommandHandler(
    GatewayAuthenticator authenticator,
    MachineStateRecorder recorder,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<IngestTelemetryCommand, StateIngestResultDto>
{
    /// <inheritdoc/>
    public Task<StateIngestResultDto> Handle(IngestTelemetryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static MachineStateSample Sample(JsonNode? item, int index)
    {
        var prefix = "events." + index.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".";
        var row = item as JsonObject ?? throw EdgeBody.Invalid("events");
        if (!Guid.TryParse(EdgeBody.Text(row["event_uuid"]), out var uuid))
        {
            throw EdgeBody.Invalid(prefix + "event_uuid");
        }

        if (!Guid.TryParse(EdgeBody.Text(row["machine_id"]), out var machineId))
        {
            throw EdgeBody.Invalid(prefix + "machine_id");
        }

        var state = EdgeBody.Text(row["state"]);
        if (state is null || !EdgeVocabulary.States.Contains(state, StringComparer.Ordinal))
        {
            throw EdgeBody.Invalid(prefix + "state");
        }

        var occurredAt = EdgeBody.Instant(row["occurred_at"]) ?? throw EdgeBody.Invalid(prefix + "occurred_at");
        return new MachineStateSample(uuid, machineId, state, occurredAt, row["payload"]?.ToJsonString());
    }

    private async Task<StateIngestResultDto> HandleCoreAsync(IngestTelemetryCommand request, CancellationToken cancellationToken)
    {
        var gateway = await authenticator.AuthenticateAsync(request.GatewayId, request.Signature, request.Body, cancellationToken).ConfigureAwait(false);
        var samples = EdgeBody.Items(request.Body, "events", EdgeBody.MaximumItems, out _).Select(Sample).ToList();
        var result = await recorder.RecordAsync(gateway.Id, samples, cancellationToken).ConfigureAwait(false);
        gateway.LastSeenAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}
