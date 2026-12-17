// <copyright file="StateIngestResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingEdge.Telemetry;

/// <summary>The outcome of a batch of state events.</summary>
/// <param name="Accepted">The stored events.</param>
/// <param name="Duplicates">The resent events.</param>
/// <param name="Rejected">The events of unknown machines.</param>
public sealed record StateIngestResultDto(int Accepted, int Duplicates, IReadOnlyList<Guid> Rejected);
