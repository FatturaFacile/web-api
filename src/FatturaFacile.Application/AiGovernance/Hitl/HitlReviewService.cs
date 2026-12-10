// <copyright file="HitlReviewService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiGovernance.AuditLogs;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiGovernance.Hitl;

/// <summary>
/// Human in the loop (EU AI Act art. 14, nLPD art. 21; Laravel "HitlService"): an AI result that would change accounting, tax or
/// HR data waits in the register as pending until a reviewer approves or rejects it. The decision is taken once and recorded
/// with the reviewer, the time and the notes.
/// </summary>
/// <param name="logs">The register.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="user">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class HitlReviewService(IRepository<AiAuditLog> logs, IUnitOfWork unitOfWork, ICurrentUserService user, IDateTimeProvider clock)
{
    /// <summary>The code of the refusal to reject without notes.</summary>
    public const string NotesRequiredCode = "hitl_notes_required";

    /// <summary>Takes the decision on a record.</summary>
    /// <param name="auditLogId">The record.</param>
    /// <param name="approve">True to approve, false to reject.</param>
    /// <param name="notes">The notes of the reviewer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decided record.</returns>
    /// <exception cref="BusinessRuleViolationException">A rejection comes without notes.</exception>
    /// <exception cref="EntityNotFoundException">The record does not exist in the company.</exception>
    /// <exception cref="ConflictException">The record is not waiting for a review.</exception>
    public async Task<AuditLogDto> DecideAsync(Guid auditLogId, bool approve, string? notes, CancellationToken cancellationToken)
    {
        if (!approve && string.IsNullOrWhiteSpace(notes))
        {
            throw new BusinessRuleViolationException(NotesRequiredCode, "Explain why the AI result is rejected.");
        }

        var log = await logs.GetByIdAsync(auditLogId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For("ai_audit_log", auditLogId);
        log.Decide(approve, user.UserId, clock.UtcNow, notes);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return AuditLogDto.From(log);
    }
}
