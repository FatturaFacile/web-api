// <copyright file="GetNoisyNeighborsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>The database time by company.</summary>
/// <param name="Window">The window.</param>
public sealed record GetNoisyNeighborsQuery(ProfilerWindow Window) : IRequest<IReadOnlyList<NoisyNeighborDto>>;
