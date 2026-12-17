// <copyright file="ListSignalMapsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingEdge.SignalMaps;

/// <summary>Lists the signal mappings.</summary>
/// <param name="MachineId">The machine filter.</param>
/// <param name="Protocol">The protocol filter.</param>
public sealed record ListSignalMapsQuery(Guid? MachineId, string? Protocol) : IQuery<IReadOnlyList<SignalMapDto>>;
