// <copyright file="ListJournalQueryHandler.cs" company="Fattura Facile">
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

/// <summary>Handles <see cref="ListJournalQuery"/>.</summary>
/// <param name="journal">The journal.</param>
/// <param name="executor">The query executor.</param>
/// <param name="directory">The names of the users.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListJournalQueryHandler(
    IRepository<PersonalDataAccessLog> journal,
    IQueryExecutor executor,
    SiemDirectory directory,
    IMapper mapper)
    : IRequestHandler<ListJournalQuery, GridPagedResult<JournalEntryDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<JournalEntryDto>> Handle(ListJournalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<JournalEntryDto>> HandleCoreAsync(ListJournalQuery request, CancellationToken cancellationToken)
    {
        var rows = journal.Query();
        if (SiemDates.Parse(request.From, endOfDay: false) is { } from)
        {
            rows = rows.Where(l => l.OccurredAt >= from);
        }

        if (SiemDates.Parse(request.To, endOfDay: true) is { } to)
        {
            rows = rows.Where(l => l.OccurredAt <= to);
        }

        if (request.EntityType is { Length: > 0 } type)
        {
            rows = rows.Where(l => l.SubjectEntityType == type);
        }

        if (Guid.TryParse(request.ActorUserId, CultureInfo.InvariantCulture, out var actor))
        {
            rows = rows.Where(l => l.ActorUserId == actor);
        }

        if (request.Action is { Length: > 0 } action)
        {
            rows = rows.Where(l => l.Action == action);
        }

        var total = await executor.CountAsync(rows, cancellationToken).ConfigureAwait(false);
        var page = await executor.ToListAsync(
            rows.OrderByDescending(l => l.OccurredAt).ThenByDescending(l => l.ChainSequence).Skip((request.Paging.Number - 1) * request.Paging.Size).Take(request.Paging.Size),
            cancellationToken).ConfigureAwait(false);
        var users = await directory.LookupAsync(page.Select(l => l.ActorUserId), cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<JournalEntryDto>(
            [.. page.Select(l => mapper.Map<JournalEntryDto>(l) with { Actor = l.ActorUserId is { } id ? users.GetValueOrDefault(id) : null })],
            total,
            request.Paging.Number,
            request.Paging.Size);
    }
}
