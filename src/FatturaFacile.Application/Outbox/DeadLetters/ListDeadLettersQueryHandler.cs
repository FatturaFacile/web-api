// <copyright file="ListDeadLettersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Outbox;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Outbox.DeadLetters;

/// <summary>Handles <see cref="ListDeadLettersQuery"/>. The repository limits the rows to the active tenant.</summary>
/// <param name="messages">The outbox.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="translator">The translator of the status label.</param>
public sealed class ListDeadLettersQueryHandler(IRepository<OutboxMessage> messages, IGridQuery grid, IMapper mapper, ITranslator translator)
    : IRequestHandler<ListDeadLettersQuery, GridResult<DeadLetterDto>>
{
    private static readonly GridColumnMap<OutboxMessage> Columns = new GridColumnMap<OutboxMessage>()
        .Add("id", m => m.Id)
        .Add("aggregate_id", m => m.AggregateId)
        .Add("event_type", m => m.EventType)
        .Add("event_version", m => m.EventVersion)
        .Add("attempts", m => m.Attempts)
        .Add("occurred_at", m => m.OccurredAt)
        .Add("dead_lettered_at", m => m.DeadLetteredAt);

    /// <inheritdoc/>
    public Task<GridResult<DeadLetterDto>> Handle(ListDeadLettersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DeadLetterDto>> HandleCoreAsync(ListDeadLettersQuery request, CancellationToken cancellationToken)
    {
        var source = messages.Query().Where(m => m.Status == OutboxMessageStatus.DeadLetter);
        if (!string.IsNullOrEmpty(request.EventType))
        {
            source = source.Where(m => m.EventType == request.EventType);
        }

        if (request.AggregateId is { } aggregateId)
        {
            source = source.Where(m => m.AggregateId == aggregateId);
        }

        var ordered = source.OrderByDescending(m => m.DeadLetteredAt).ThenByDescending(m => m.Id);
        var result = await grid.ExecuteAsync(ordered, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<DeadLetterDto>(result.Values!);
        }

        var label = await translator.MessageAsync("outbox.status.DeadLetter", nameof(OutboxMessageStatus.DeadLetter), cancellationToken).ConfigureAwait(false);
        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<DeadLetterDto>(
            [.. page.Items.Select(m => mapper.Map<DeadLetterDto>(m) with { StatusLabel = label })],
            page.Total,
            page.CurrentPage,
            page.PerPage));
    }
}
