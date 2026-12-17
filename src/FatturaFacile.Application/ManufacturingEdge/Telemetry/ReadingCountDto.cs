// <copyright file="ReadingCountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingEdge.Telemetry;

/// <summary>The outcome of the numeric readings of a batch.</summary>
/// <param name="Accepted">The stored readings.</param>
/// <param name="Duplicates">The resent readings.</param>
public sealed record ReadingCountDto(int Accepted, int Duplicates);
