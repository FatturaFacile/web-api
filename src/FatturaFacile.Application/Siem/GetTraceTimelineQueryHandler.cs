// <copyright file="GetTraceTimelineQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Siem;
using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Handles <see cref="GetTraceTimelineQuery"/>.</summary>
/// <param name="errors">The errors.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetTraceTimelineQueryHandler(
    IRepository<TechnicalErrorLog> errors,
    IQueryExecutor executor,
    IMapper mapper)
    : IRequestHandler<GetTraceTimelineQuery, TraceTimelineDto>
{
    /// <inheritdoc/>
    public Task<TraceTimelineDto> Handle(GetTraceTimelineQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TraceTimelineDto> HandleCoreAsync(GetTraceTimelineQuery request, CancellationToken cancellationToken)
    {
        var trace = request.TraceId.ToLowerInvariant();
        var rows = await executor.ToListAsync(errors.Query().Where(e => e.TraceId == trace).OrderBy(e => e.OccurredAt).Take(500), cancellationToken).ConfigureAwait(false);
        return rows.Count == 0
            ? throw EntityNotFoundException.For("Trace", trace)
            : new TraceTimelineDto
            {
                TraceId = trace,
                Components = [.. rows.Select(e => e.ServiceComponent).Distinct(StringComparer.Ordinal)],
                Timeline = [.. rows.Select(mapper.Map<TechnicalErrorDto>)],
            };
    }
}
