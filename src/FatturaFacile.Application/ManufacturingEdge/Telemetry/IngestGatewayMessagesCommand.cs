// <copyright file="IngestGatewayMessagesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingEdge.Telemetry;

/// <summary>A signed batch of raw protocol messages.</summary>
/// <param name="GatewayId">The gateway header.</param>
/// <param name="Signature">The signature header.</param>
/// <param name="Body">The raw body.</param>
public sealed record IngestGatewayMessagesCommand(string? GatewayId, string? Signature, string Body) : ICommand<GatewayIngestResultDto>;
