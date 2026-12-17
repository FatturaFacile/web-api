// <copyright file="MachineStateSample.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingEdge.Telemetry;

/// <summary>A machine state to record.</summary>
/// <param name="EventUuid">The identifier of the event.</param>
/// <param name="MachineId">The machine.</param>
/// <param name="State">The state.</param>
/// <param name="OccurredAt">When it began, in UTC.</param>
/// <param name="Payload">The JSON payload.</param>
public sealed record MachineStateSample(Guid EventUuid, Guid MachineId, string State, DateTime OccurredAt, string? Payload);
