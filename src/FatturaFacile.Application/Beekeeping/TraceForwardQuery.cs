// <copyright file="TraceForwardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Traces an apiary, intake or batch forward to the jar lots.
/// </summary>
/// <param name="Type">"apiary" (default), "intake" or "batch".</param>
/// <param name="Id">The identifier of the reference.</param>
public sealed record TraceForwardQuery(string? Type, string? Id) : IQuery<TraceabilityDto>;
