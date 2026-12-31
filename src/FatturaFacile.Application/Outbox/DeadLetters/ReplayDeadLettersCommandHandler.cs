// <copyright file="ReplayDeadLettersCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Outbox;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Outbox.DeadLetters;

/// <summary>Handles <see cref="ReplayDeadLettersCommand"/>. The repository limits the rows to the active tenant.</summary>
/// <param name="messages">The outbox.</param>
/// <param name="executor">The query executor.</param>
/// <param name="time">The clock.</param>
/// <param name="logger">The logger.</param>
public sealed partial class ReplayDeadLettersCommandHandler(
    IRepository<OutboxMessage> messages,
    IQueryExecutor executor,
    TimeProvider time,
    ILogger<ReplayDeadLettersCommandHandler> logger)
    : IRequestHandler<ReplayDeadLettersCommand, ReplayResultDto>
{
    /// <inheritdoc/>
    public Task<ReplayResultDto> Handle(ReplayDeadLettersCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [LoggerMessage(EventId = 3410, Level = LogLevel.Information, Message = "Dead letter {EventId} of aggregate {AggregateId} replayed for tenant {TenantId} (correlation {CorrelationId})")]
    private static partial void LogReplayed(ILogger logger, Guid eventId, Guid aggregateId, Guid? tenantId, string? correlationId);

    private async Task<ReplayResultDto> HandleCoreAsync(ReplayDeadLettersCommand request, CancellationToken cancellationToken)
    {
        var source = messages.Query().Where(m => m.Status == OutboxMessageStatus.DeadLetter);
        if (request.MessageIds is { Count: > 0 } selected)
        {
            var ids = selected.ToList();
            source = source.Where(m => ids.Contains(m.Id));
        }

        if (!string.IsNullOrWhiteSpace(request.EventType))
        {
            source = source.Where(m => m.EventType == request.EventType);
        }

        if (request.AggregateId is { } aggregateId)
        {
            source = source.Where(m => m.AggregateId == aggregateId);
        }

        var ordered = source.OrderBy(m => m.DeadLetteredAt).ThenBy(m => m.Sequence).Take(ReplayDeadLettersCommand.MaxMessages + 1);
        var rows = await executor.ToListAsync(ordered, cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0 && request.MessageIds is { Count: > 0 })
        {
            throw OutboxErrors.DeadLetterNotFound();
        }

        var now = time.GetUtcNow().UtcDateTime;
        var replayed = rows.Take(ReplayDeadLettersCommand.MaxMessages).ToList();
        foreach (var message in replayed)
        {
            OutboxStateMachine.ResetForReplay(message, now);
            messages.Update(message);
            LogReplayed(logger, message.Id, message.AggregateId, message.TenantId, message.CorrelationId);
        }

        return new ReplayResultDto(replayed.Count, [.. replayed.Select(m => m.Id)], rows.Count > replayed.Count);
    }
}
