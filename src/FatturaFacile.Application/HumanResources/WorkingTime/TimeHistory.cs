// <copyright file="TimeHistory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Writes the tamper-evident history of the working time records and extends its hash chain.</summary>
/// <param name="history">The history.</param>
/// <param name="executor">The query executor.</param>
/// <param name="actors">The actors.</param>
/// <param name="tenant">The tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class TimeHistory(IRepository<TimeAuditRecord> history, IQueryExecutor executor, TimeActors actors, ITenantProvider tenant, TimeProvider clock)
{
    /// <summary>Appends an entry, hashed together with the previous entry of the company.</summary>
    /// <param name="draft">What happened.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendAsync(TimeAuditDraft draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        return AppendCoreAsync(draft, cancellationToken);
    }

    private async Task AppendCoreAsync(TimeAuditDraft draft, CancellationToken cancellationToken)
    {
        var occurredAt = TimeClock.StartOfSecond(clock.GetUtcNow().UtcDateTime);
        var actor = actors.RequireUserId();
        var previous = (await executor.ToListAsync(
            history.Query()
                .Where(x => x.RecordHash != null)
                .OrderByDescending(x => x.OccurredAt)
                .ThenByDescending(x => x.Id)
                .Select(x => x.RecordHash)
                .Take(1),
            cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var content = new TimeAuditContent(tenant.TenantId ?? Guid.Empty, draft.UserId, draft.EntityType, draft.EntityId, draft.Action, draft.Before, draft.After, actor, occurredAt);
        await history.AddAsync(
            new TimeAuditRecord
            {
                UserId = draft.UserId,
                EntityType = draft.EntityType,
                EntityId = draft.EntityId,
                Action = draft.Action,
                BeforeValues = TimeAuditChain.Canonical(draft.Before),
                AfterValues = TimeAuditChain.Canonical(draft.After),
                Reason = draft.Reason,
                ActorId = actor,
                ActorName = actors.ActorName,
                OccurredAt = occurredAt,
                PrevHash = previous,
                RecordHash = TimeAuditChain.ComputeHash(content, previous),
            },
            cancellationToken).ConfigureAwait(false);
    }
}
