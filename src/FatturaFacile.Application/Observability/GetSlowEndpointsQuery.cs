// <copyright file="GetSlowEndpointsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>The slowest routes.</summary>
/// <param name="Window">The window.</param>
public sealed record GetSlowEndpointsQuery(ProfilerWindow Window) : IRequest<IReadOnlyList<SlowEndpointDto>>;
