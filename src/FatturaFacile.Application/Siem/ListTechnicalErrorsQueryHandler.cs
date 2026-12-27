// <copyright file="ListTechnicalErrorsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Siem;
using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Handles <see cref="ListTechnicalErrorsQuery"/>.</summary>
/// <param name="errors">The errors.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListTechnicalErrorsQueryHandler(
    IRepository<TechnicalErrorLog> errors,
    IQueryExecutor executor,
    IDateTimeProvider clock,
    IMapper mapper)
    : IRequestHandler<ListTechnicalErrorsQuery, TechnicalErrorPage>
{
    /// <inheritdoc/>
    public Task<TechnicalErrorPage> Handle(ListTechnicalErrorsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<ErrorBucketDto> Series(IReadOnlyList<TechnicalErrorLog> rows, string? bucket)
    {
        var format = string.Equals(bucket, "day", StringComparison.Ordinal) ? "yyyy-MM-dd" : "yyyy-MM-dd HH:00";
        return
        [
            .. rows.GroupBy(e => e.OccurredAt.ToString(format, CultureInfo.InvariantCulture), StringComparer.Ordinal)
                .OrderBy(g => g.Key, StringComparer.Ordinal)
                .Select(g => new ErrorBucketDto
                {
                    Bucket = g.Key,
                    Http4xx = g.Count(e => e.HttpStatusCode is >= 400 and < 500),
                    Http5xx = g.Count(e => e.HttpStatusCode >= 500),
                    FailedJobs = g.Count(e => string.Equals(e.ServiceComponent, ServiceComponents.QueueWorker, StringComparison.Ordinal)),
                }),
        ];
    }

    private async Task<TechnicalErrorPage> HandleCoreAsync(ListTechnicalErrorsQuery request, CancellationToken cancellationToken)
    {
        var from = SiemDates.Parse(request.From, endOfDay: false) ?? clock.UtcNow.AddDays(-1);
        var to = SiemDates.Parse(request.To, endOfDay: true) ?? clock.UtcNow.AddMinutes(1);
        var range = errors.Query().Where(e => e.OccurredAt >= from && e.OccurredAt <= to);
        var rows = range;
        if (request.TraceId is { Length: > 0 } trace)
        {
            var wanted = trace.ToLowerInvariant();
            rows = rows.Where(e => e.TraceId == wanted);
        }

        if (request.ServiceComponent is { Length: > 0 } component)
        {
            rows = rows.Where(e => e.ServiceComponent == component);
        }

        if (request.Severity is { Length: > 0 } severity)
        {
            rows = rows.Where(e => e.Severity == severity);
        }

        var total = await executor.CountAsync(rows, cancellationToken).ConfigureAwait(false);
        var page = await executor.ToListAsync(
            rows.OrderByDescending(e => e.OccurredAt).Skip((request.Paging.Number - 1) * request.Paging.Size).Take(request.Paging.Size),
            cancellationToken).ConfigureAwait(false);
        var trend = await executor.ToListAsync(range.OrderBy(e => e.OccurredAt).Take(20_000), cancellationToken).ConfigureAwait(false);
        var items = new GridPagedResult<TechnicalErrorDto>([.. page.Select(mapper.Map<TechnicalErrorDto>)], total, request.Paging.Number, request.Paging.Size);
        return new TechnicalErrorPage(new TechnicalErrorSearchDto { Errors = items.Items, Series = Series(trend, request.Bucket) }, items.ToMeta());
    }
}
