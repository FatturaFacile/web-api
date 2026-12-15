// <copyright file="ResolveScanConflictCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>Handles <see cref="ResolveScanConflictCommand"/>. A retry refused again stays a conflict with the new reason.</summary>
/// <param name="logs">The logs.</param>
/// <param name="engine">The sync engine.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ResolveScanConflictCommandHandler(
    IRepository<WmsScanSyncLog> logs,
    ScanSyncEngine engine,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ResolveScanConflictCommand, ScanSyncLogDto>
{
    /// <inheritdoc />
    public Task<ScanSyncLogDto> Handle(ResolveScanConflictCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WmsScanSyncLog> LoadAsync(Guid id, CancellationToken cancellationToken) =>
        await logs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.ScanSyncLogNotFound();

    private void Decide(WmsScanSyncLog log, ResolveScanConflictCommand command)
    {
        var status = string.Equals(command.Action, ResolveScanConflictCommandValidator.Discard, StringComparison.Ordinal)
            ? WmsScanSyncStatuses.Discarded
            : WmsScanSyncStatuses.Resolved;
        log.Decide(command.Action!, status, command.Note, currentUser.UserId, clock.UtcNow);
    }

    private async Task<ScanSyncLogDto> HandleCoreAsync(ResolveScanConflictCommand command, CancellationToken cancellationToken)
    {
        var log = await LoadAsync(command.LogId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(log.Status, WmsScanSyncStatuses.Conflict, StringComparison.Ordinal))
        {
            throw WmsErrors.ScanSyncNotAConflict();
        }

        if (string.Equals(command.Action, ResolveScanConflictCommandValidator.Retry, StringComparison.Ordinal))
        {
            var refusal = await engine.RetryAsync(
                log,
                (applied, json) =>
                {
                    applied.Complete(json, clock.UtcNow);
                    Decide(applied, command);
                },
                cancellationToken).ConfigureAwait(false);
            log = await LoadAsync(command.LogId, cancellationToken).ConfigureAwait(false);
            if (refusal is not null)
            {
                log.StillRefused(refusal.Code, refusal.Message.Length > 500 ? refusal.Message[..500] : refusal.Message);
                logs.Update(log);
            }
        }
        else
        {
            Decide(log, command);
            logs.Update(log);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ScanSyncLogDto>(log);
    }
}
