// <copyright file="IngestGatewayMessagesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingEdge.Telemetry;

/// <summary>Converts the messages of a gateway with the signal mappings into state events and readings.</summary>
/// <param name="authenticator">The authenticator.</param>
/// <param name="recorder">The state recorder.</param>
/// <param name="maps">The mappings.</param>
/// <param name="readings">The readings.</param>
/// <param name="machines">The machines.</param>
/// <param name="phases">The operator board phases.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IngestGatewayMessagesCommandHandler(
    GatewayAuthenticator authenticator,
    MachineStateRecorder recorder,
    IRepository<ManufacturingMachineSignalMap> maps,
    IRepository<ManufacturingMachineReading> readings,
    IRepository<ManufacturingMachine> machines,
    IRepository<ManufacturingMesPhase> phases,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<IngestGatewayMessagesCommand, GatewayIngestResultDto>
{
    /// <inheritdoc/>
    public Task<GatewayIngestResultDto> Handle(IngestGatewayMessagesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GatewayIngestResultDto> HandleCoreAsync(IngestGatewayMessagesCommand request, CancellationToken cancellationToken)
    {
        var gateway = await authenticator.AuthenticateAsync(request.GatewayId, request.Signature, request.Body, cancellationToken).ConfigureAwait(false);
        var messages = EdgeBody.Items(request.Body, "messages", EdgeBody.MaximumItems, out var root);
        var protocol = EdgeBody.Text(root["protocol"]);
        if (protocol is null || !EdgeVocabulary.Protocols.Contains(protocol, StringComparer.Ordinal))
        {
            throw EdgeBody.Invalid("protocol");
        }

        var gatewayId = gateway.Id;
        var active = await maps.ListAsync(m => m.Protocol == protocol && m.IsActive && (m.GatewayId == null || m.GatewayId == gatewayId), cancellationToken).ConfigureAwait(false);
        var receivedAt = clock.UtcNow;
        List<GatewayMessageError> errors = [];
        List<MachineStateSample> states = [];
        List<ManufacturingMachineReading> numbers = [];
        var unmapped = 0;
        var invalid = 0;
        for (var index = 0; index < messages.Count; index++)
        {
            IReadOnlyList<RawSignal> signals;
            try
            {
                signals = GatewayMessageReader.Extract(protocol, messages[index] as JsonObject ?? throw new InvalidGatewayMessageException("A message must be an object."), receivedAt);
            }
            catch (InvalidGatewayMessageException exception)
            {
                errors.Add(new GatewayMessageError(index, exception.Message));
                continue;
            }

            foreach (var signal in signals)
            {
                var matching = active.Where(m => GatewayMessageReader.Matches(protocol, signal.SourceKey, m.SourceKey)).ToArray();
                unmapped += matching.Length == 0 ? 1 : 0;
                foreach (var map in matching)
                {
                    var raw = SignalDecoder.Select(signal, map);
                    var rawText = raw?.ToJsonString() ?? "null";
                    var uuid = StableId.From(string.Join('|', gatewayId, map.Id, signal.SourceKey, signal.OccurredAt.ToString("O", CultureInfo.InvariantCulture), rawText));
                    var payload = new JsonObject { ["protocol"] = protocol, ["source_key"] = signal.SourceKey, ["raw"] = raw?.DeepClone() }.ToJsonString();
                    if (string.Equals(map.Signal, ManufacturingMachineSignalMap.StateSignal, StringComparison.Ordinal))
                    {
                        if (SignalDecoder.State(map, raw) is { } state)
                        {
                            states.Add(new MachineStateSample(uuid, map.MachineId, state, signal.OccurredAt, payload));
                        }
                        else
                        {
                            invalid++;
                        }
                    }
                    else if (SignalDecoder.Value(map, raw) is { } value)
                    {
                        numbers.Add(new ManufacturingMachineReading
                        {
                            GatewayId = gatewayId,
                            MachineId = map.MachineId,
                            ReadingUuid = uuid,
                            Signal = map.Signal,
                            Value = value,
                            Unit = map.Unit,
                            OccurredAt = signal.OccurredAt,
                            Payload = payload,
                        });
                    }
                    else
                    {
                        invalid++;
                    }
                }
            }
        }

        var stateResult = await recorder.RecordAsync(gatewayId, states, cancellationToken).ConfigureAwait(false);
        var readingResult = await StoreAsync(numbers, cancellationToken).ConfigureAwait(false);
        gateway.LastSeenAt = receivedAt;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new GatewayIngestResultDto(messages.Count, states.Count + numbers.Count, unmapped, invalid, stateResult, readingResult, errors);
    }

    private async Task<ReadingCountDto> StoreAsync(List<ManufacturingMachineReading> numbers, CancellationToken cancellationToken)
    {
        var uuids = numbers.ConvertAll(r => r.ReadingUuid);
        var seen = (await readings.ListAsync(r => uuids.Contains(r.ReadingUuid), cancellationToken).ConfigureAwait(false)).Select(r => r.ReadingUuid).ToHashSet();
        var machineIds = numbers.Select(r => r.MachineId).Distinct().ToList();
        var known = (await machines.ListAsync(m => machineIds.Contains(m.Id), cancellationToken).ConfigureAwait(false)).Select(m => m.Id).ToHashSet();
        var open = await phases.ListAsync(p => p.MachineId != null && machineIds.Contains(p.MachineId.Value), cancellationToken).ConfigureAwait(false);
        var accepted = 0;
        var duplicates = 0;
        foreach (var reading in numbers)
        {
            if (seen.Contains(reading.ReadingUuid))
            {
                duplicates++;
            }
            else if (known.Contains(reading.MachineId))
            {
                _ = seen.Add(reading.ReadingUuid);
                reading.ProductionOrderOperationId = MachineStateRecorder.RunningOperation(open, reading.MachineId, reading.OccurredAt);
                await readings.AddAsync(reading, cancellationToken).ConfigureAwait(false);
                accepted++;
            }
        }

        return new ReadingCountDto(accepted, duplicates);
    }
}
