// <copyright file="IngestTelemetryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingEdge.Telemetry;

/// <summary>A signed batch of machine state events.</summary>
/// <param name="GatewayId">The gateway header.</param>
/// <param name="Signature">The signature header.</param>
/// <param name="Body">The raw body.</param>
public sealed record IngestTelemetryCommand(string? GatewayId, string? Signature, string Body) : ICommand<StateIngestResultDto>;
