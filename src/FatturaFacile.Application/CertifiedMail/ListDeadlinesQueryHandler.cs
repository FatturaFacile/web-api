// <copyright file="ListDeadlinesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Handles <see cref="ListDeadlinesQuery"/>.
/// </summary>
/// <param name="deadlines">The deadlines.</param>
/// <param name="messages">The messages.</param>
/// <param name="views">The views.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListDeadlinesQueryHandler(
    IRepository<LegalDeadline> deadlines,
    IRepository<CertifiedMessage> messages,
    CertifiedMailViews views,
    IQueryExecutor executor)
    : IRequestHandler<ListDeadlinesQuery, GridPagedResult<DeadlineDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<DeadlineDto>> Handle(ListDeadlinesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<DeadlineDto>> HandleCoreAsync(ListDeadlinesQuery request, CancellationToken cancellationToken)
    {
        var query = deadlines.Query();
        if (!string.IsNullOrEmpty(request.UrgencyLevel))
        {
            query = query.Where(d => d.UrgencyLevel == request.UrgencyLevel);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(d => d.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.MessageId))
        {
            var messageId = CertifiedMailFilters.Id(request.MessageId);
            query = query.Where(d => d.MessageId == messageId);
        }

        if (CertifiedMailFilters.DayStart(request.DueFrom) is { } from)
        {
            query = query.Where(d => d.DueAt >= from);
        }

        if (CertifiedMailFilters.DayEnd(request.DueTo) is { } to)
        {
            query = query.Where(d => d.DueAt <= to);
        }

        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(
            query.OrderBy(d => d.DueAt).ThenBy(d => d.Id).Skip((request.Page - 1) * request.PerPage).Take(request.PerPage),
            cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(d => d.MessageId).Distinct().ToList();
        var subjects = (await messages.ListAsync(m => ids.Contains(m.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(m => m.Id, m => m.Subject);
        var items = rows.Select(d =>
        {
            var view = views.ToView(d);
            view.MessageSubject = subjects.GetValueOrDefault(d.MessageId);
            return view;
        }).ToList();
        return new GridPagedResult<DeadlineDto>(items, total, request.Page, request.PerPage);
    }
}
