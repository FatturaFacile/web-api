// <copyright file="ResolveRetailSyncConflictCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="ResolveRetailSyncConflictCommand"/>.</summary>
/// <param name="conflicts">The conflicts.</param>
/// <param name="sales">The intake of offline sales.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ResolveRetailSyncConflictCommandHandler(
    IRepository<RetailSyncConflict> conflicts,
    RetailOfflineSales sales,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<ResolveRetailSyncConflictCommand, RetailSyncConflictDto>
{
    /// <inheritdoc/>
    public Task<RetailSyncConflictDto> Handle(ResolveRetailSyncConflictCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetailSyncConflictDto> HandleCoreAsync(ResolveRetailSyncConflictCommand request, CancellationToken cancellationToken)
    {
        var conflict = await conflicts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(RetailSyncConflict), request.Id);
        if (conflict.ResolvedAt is not null)
        {
            throw new BusinessRuleViolationException("pos_sync_conflict_resolved", "This conflict is already settled.");
        }

        if (string.Equals(request.Action, "reassign", StringComparison.Ordinal))
        {
            var sale = RetailSyncPayload.Read(conflict.PayloadJson) with { PosSessionId = request.PosSessionId };
            var outcome = await sales.IngestAsync(sale, conflict.PosTerminalId, retry: true, cancellationToken).ConfigureAwait(false);
            if (string.Equals(outcome.Status, RetailSyncStatuses.Conflict, StringComparison.Ordinal))
            {
                throw new FieldRuleViolationException("pos_sync_reassign_failed", "pos_session_id", outcome.Reason!);
            }

            // The intake started a new unit of work.
            conflict = (await conflicts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false))!;
        }

        conflict.Resolution = request.Note ?? request.Action;
        conflict.ResolvedAt = clock.UtcNow;
        conflict.ResolvedBy = currentUser.UserId;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RetailSyncConflictDto>(conflict);
    }
}
