// <copyright file="VerifyAuditIntegrityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AuditLedger.Integrity;

/// <summary>
/// Handles <see cref="VerifyAuditIntegrityCommand"/>: records a run, verifies the chain against its checkpoints, stores the outcome
/// and writes an "AUDIT_INTEGRITY_VERIFIED" entry to the ledger. A run that stays queued or running for more than two hours is
/// considered dead and does not block a new one.
/// </summary>
/// <param name="runs">The verification runs.</param>
/// <param name="reader">The reader of the chain.</param>
/// <param name="verifier">The verifier.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenantProvider">The tenant scope.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class VerifyAuditIntegrityCommandHandler(
    IRepository<AuditIntegrityRun> runs,
    AuditChainReader reader,
    AuditChainVerifier verifier,
    IAuditLedger ledger,
    IQueryExecutor executor,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IMapper mapper)
    : IRequestHandler<VerifyAuditIntegrityCommand, AuditIntegrityRunDto>
{
    /// <summary>
    /// How long a queued or running verification blocks a new one, in minutes.
    /// </summary>
    public const int StaleRunMinutes = 120;

    /// <inheritdoc/>
    public Task<AuditIntegrityRunDto> Handle(VerifyAuditIntegrityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<AuditIntegrityRunDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new InvalidOperationException("The audit ledger needs a tenant.");
        var now = clock.UtcNow;
        var stale = now.AddMinutes(-StaleRunMinutes);
        var active = await executor.ToListAsync(
            runs.Query().Where(r => r.TenantId == tenantId && (r.Status == AuditIntegrityRun.StatusQueued || r.Status == AuditIntegrityRun.StatusRunning) && r.CreatedAt > stale).Take(1),
            cancellationToken).ConfigureAwait(false);
        if (active.Count > 0)
        {
            throw AuditLedgerErrors.AlreadyRunning(active[0].Id);
        }

        var run = AuditIntegrityRun.Queue(tenantId, AuditIntegrityRun.TriggerManual, currentUser.UserId, now);
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        run.Start(now);
        try
        {
            var anchors = await reader.AnchorsAsync(tenantId, cancellationToken).ConfigureAwait(false);
            var result = await verifier.VerifyAsync(reader.EntriesAsync(tenantId, restoreId: null, cancellationToken: cancellationToken), anchors, cancellationToken).ConfigureAwait(false);
            run.Complete(result.Outcome, result.VerifiedEntries, result.BrokenAtSequence, result.MissingFromSequence, result.MissingToSequence, result.LastSequence, clock.UtcNow);
        }
        catch (InvalidOperationException exception)
        {
            run.Fail(exception.Message, clock.UtcNow);
            return mapper.Map<AuditIntegrityRunDto>(run);
        }

        await ledger.AppendAsync(
            new AppendAuditEntry(
                AuditLedgerModule.LedgerModuleCode,
                "AUDIT_INTEGRITY_VERIFIED",
                "AuditChain",
                run.Id.ToString("D"),
                After: new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["run_id"] = run.Id,
                    ["trigger"] = run.Trigger,
                    ["outcome"] = run.Outcome,
                    ["verified_entries"] = run.VerifiedEntries,
                    ["broken_at_sequence"] = run.BrokenAtSequence,
                    ["missing_from_sequence"] = run.MissingFromSequence,
                    ["missing_to_sequence"] = run.MissingToSequence,
                },
                Category: AuditCategories.Platform),
            cancellationToken).ConfigureAwait(false);
        return mapper.Map<AuditIntegrityRunDto>(run);
    }
}
