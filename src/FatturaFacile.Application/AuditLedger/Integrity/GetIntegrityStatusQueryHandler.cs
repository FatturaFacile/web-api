// <copyright file="GetIntegrityStatusQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AuditLedger.Integrity;

/// <summary>
/// Handles <see cref="GetIntegrityStatusQuery"/>. The status is "running" while a verification is queued or running, otherwise the
/// outcome of the latest completed verification, or "never_verified".
/// </summary>
/// <param name="entries">The ledger repository.</param>
/// <param name="checkpoints">The checkpoints.</param>
/// <param name="runs">The verification runs.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenantProvider">The tenant scope.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetIntegrityStatusQueryHandler(
    IRepository<AuditLedgerEntry> entries,
    IRepository<AuditCheckpoint> checkpoints,
    IRepository<AuditIntegrityRun> runs,
    IQueryExecutor executor,
    ITenantProvider tenantProvider,
    IMapper mapper)
    : IRequestHandler<GetIntegrityStatusQuery, AuditIntegrityStatusDto>
{
    /// <summary>
    /// The number of checkpoints the status lists.
    /// </summary>
    public const int CheckpointsShown = 10;

    /// <inheritdoc/>
    public Task<AuditIntegrityStatusDto> Handle(GetIntegrityStatusQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<AuditIntegrityStatusDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId;
        var tail = await executor.ToListAsync(entries.Query().Where(e => e.TenantId == tenantId).OrderByDescending(e => e.Sequence).Take(1), cancellationToken).ConfigureAwait(false);
        var latest = await executor.ToListAsync(
            checkpoints.Query().Where(c => c.TenantId == tenantId).OrderByDescending(c => c.Sequence).ThenByDescending(c => c.CreatedAt).Take(CheckpointsShown),
            cancellationToken).ConfigureAwait(false);
        var running = await executor.ToListAsync(
            runs.Query().Where(r => r.TenantId == tenantId && (r.Status == AuditIntegrityRun.StatusQueued || r.Status == AuditIntegrityRun.StatusRunning)).OrderByDescending(r => r.CreatedAt).Take(1),
            cancellationToken).ConfigureAwait(false);
        var completed = await executor.ToListAsync(
            runs.Query().Where(r => r.TenantId == tenantId && r.Status == AuditIntegrityRun.StatusCompleted).OrderByDescending(r => r.FinishedAt).Take(1),
            cancellationToken).ConfigureAwait(false);

        var last = completed.Count == 0 ? null : completed[0];
        var status = running.Count > 0 ? "running" : last?.Outcome ?? "never_verified";
        return new AuditIntegrityStatusDto(
            status,
            tail.Count == 0 ? null : new AuditTailDto(tail[0].Sequence, tail[0].RecordHash),
            running.Count == 0 ? null : running[0].Id,
            last is null ? null : mapper.Map<AuditIntegrityRunDto>(last),
            latest.Count == 0 ? null : mapper.Map<AuditLastCheckpointDto>(latest[0]),
            [.. latest.Select(mapper.Map<AuditCheckpointDto>)]);
    }
}
