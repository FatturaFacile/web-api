// <copyright file="ListFpaDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Handles <see cref="ListFpaDocumentsQuery"/>.
/// </summary>
/// <param name="documents">The envelopes.</param>
/// <param name="executor">Runs the queries.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListFpaDocumentsQueryHandler(IRepository<FpaDocument> documents, IQueryExecutor executor, IMapper mapper)
    : IRequestHandler<ListFpaDocumentsQuery, FpaDocumentPage>
{
    private const int DefaultPerPage = 25;

    /// <inheritdoc />
    public Task<FpaDocumentPage> Handle(ListFpaDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FpaDocumentPage> HandleCoreAsync(ListFpaDocumentsQuery request, CancellationToken cancellationToken)
    {
        var query = documents.Query();
        if (!string.IsNullOrEmpty(request.Direction))
        {
            query = query.Where(d => d.Direction == request.Direction);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(d => d.Status == request.Status);
        }

        var perPage = request.PerPage ?? DefaultPerPage;
        var page = Math.Max(1, request.Page ?? 1);
        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var skip = (int)Math.Min((page - 1L) * perPage, int.MaxValue);
        var rows = await executor
            .ToListAsync(query.OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id).Skip(skip).Take(perPage), cancellationToken)
            .ConfigureAwait(false);

        var counters = (await executor
            .ToListAsync(documents.Query().GroupBy(d => d.Status).Select(g => new KeyValuePair<string, int>(g.Key, g.Count())), cancellationToken)
            .ConfigureAwait(false))
            .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);

        return new FpaDocumentPage(
            new GridPagedResult<FpaDocumentDto>([.. rows.Select(mapper.Map<FpaDocumentDto>)], total, page, perPage),
            new FpaKpiDto(
                counters.GetValueOrDefault(FpaStatuses.Validated) + counters.GetValueOrDefault(FpaStatuses.DigitallySigned),
                counters.GetValueOrDefault(FpaStatuses.Transmitted) + counters.GetValueOrDefault(FpaStatuses.Queued),
                counters.GetValueOrDefault(FpaStatuses.Delivered),
                counters.GetValueOrDefault(FpaStatuses.Undelivered),
                counters.GetValueOrDefault(FpaStatuses.Rejected),
                counters.GetValueOrDefault(FpaStatuses.InboundReceived)));
    }
}
