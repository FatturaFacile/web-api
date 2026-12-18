// <copyright file="ListTimeBankLedgerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="ListTimeBankLedgerQuery"/>: the immutable postings of an employee, newest first.</summary>
/// <param name="directory">The employees.</param>
/// <param name="postings">The postings.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="views">The views.</param>
public sealed class ListTimeBankLedgerQueryHandler(AttendanceDirectory directory, IRepository<AttTimeBankTransaction> postings, IGridQuery gridQuery, AttendanceViews views)
    : IRequestHandler<ListTimeBankLedgerQuery, GridResult<AttTimeBankTransactionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<AttTimeBankTransactionDto>> Handle(ListTimeBankLedgerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<AttTimeBankTransactionDto>> HandleCoreAsync(ListTimeBankLedgerQuery request, CancellationToken cancellationToken)
    {
        var userId = await directory.ResolveAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        _ = await directory.EmployeeAsync(userId, cancellationToken).ConfigureAwait(false);
        var query = postings.Query().Where(t => t.UserId == userId);
        if (request.Bucket is { } bucket)
        {
            query = query.Where(t => t.Bucket == bucket);
        }

        if (request.Type is { } type)
        {
            query = query.Where(t => t.Type == type);
        }

        if (request.From is { } from)
        {
            query = query.Where(t => t.EffectiveDate >= from);
        }

        if (request.To is { } to)
        {
            query = query.Where(t => t.EffectiveDate <= to);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(t => t.EffectiveDate).ThenByDescending(t => t.Id), AttListing.Postings, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(views.Transaction);
    }
}
