// <copyright file="GatewayIngestResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingEdge.Telemetry;

/// <summary>The outcome of a batch of raw protocol messages.</summary>
/// <param name="Messages">The received messages.</param>
/// <param name="Samples">The values converted.</param>
/// <param name="Unmapped">The signals with no mapping.</param>
/// <param name="Invalid">The values that could not be converted.</param>
/// <param name="States">The state events.</param>
/// <param name="Readings">The readings.</param>
/// <param name="Errors">The unreadable messages.</param>
public sealed record GatewayIngestResultDto(
    int Messages,
    int Samples,
    int Unmapped,
    int Invalid,
    StateIngestResultDto States,
    ReadingCountDto Readings,
    IReadOnlyList<GatewayMessageError> Errors);
