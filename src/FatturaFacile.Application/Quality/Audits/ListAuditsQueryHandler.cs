// <copyright file="ListAuditsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Handles <see cref="ListAuditsQuery"/>.</summary>
/// <param name="book">The audits.</param>
/// <param name="audits">The audit repository.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListAuditsQueryHandler(AuditBook book, IRepository<QualityAudit> audits, IGridQuery gridQuery) : IRequestHandler<ListAuditsQuery, GridResult<AuditDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<AuditDto>> Handle(ListAuditsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<AuditDto>> HandleCoreAsync(ListAuditsQuery request, CancellationToken cancellationToken)
    {

        var query = audits.Query();
        if (request.Status is { } status)
        {
            query = query.Where(a => a.Status == status);
        }

        if (request.AuditType is { } type)
        {
            query = query.Where(a => a.AuditType == type);
        }

        var ordered = query.OrderByDescending(a => a.PlannedDate).ThenByDescending(a => a.Number);
        var result = await gridQuery.ExecuteAsync(ordered, AuditListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(book.Summarize);
    }
}
