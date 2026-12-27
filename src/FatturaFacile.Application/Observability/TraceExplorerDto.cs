// <copyright file="TraceExplorerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The result of the trace and log explorer.</summary>
/// <param name="Requests">The sampled requests.</param>
/// <param name="Queries">The statements of their traces.</param>
/// <param name="Logs">The technical errors of their traces.</param>
public sealed record TraceExplorerDto(IReadOnlyList<TracedRequestDto> Requests, IReadOnlyList<TracedQueryDto> Queries, IReadOnlyList<TracedLogDto> Logs);
