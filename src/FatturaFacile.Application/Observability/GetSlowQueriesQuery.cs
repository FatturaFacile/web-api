// <copyright file="GetSlowQueriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>The slowest statements.</summary>
/// <param name="Window">The window.</param>
public sealed record GetSlowQueriesQuery(ProfilerWindow Window) : IRequest<IReadOnlyList<SlowQueryDto>>;
