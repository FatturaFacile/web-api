// <copyright file="TraceBackwardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Traces a jar lot back to the batch, supers, apiaries and treatments.
/// </summary>
/// <param name="JarLotCode">The jar lot code.</param>
public sealed record TraceBackwardQuery(string JarLotCode) : IQuery<TraceabilityDto>;
