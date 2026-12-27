// <copyright file="CancelBackgroundTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.PlatformScalability;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Cancels a pending task at once; a running one stops at its next check.</summary>
/// <param name="finder">The finder.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="options">The options.</param>
/// <param name="time">The time.</param>
public sealed class CancelBackgroundTaskCommandHandler(BackgroundTaskFinder finder, IAuditLedger ledger, IMapper mapper, IOptions<PlatformScaleOptions> options, TimeProvider time)
    : IRequestHandler<CancelBackgroundTaskCommand, BackgroundTaskDto>
{
    /// <inheritdoc/>
    public Task<BackgroundTaskDto> Handle(CancelBackgroundTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BackgroundTaskDto> HandleCoreAsync(CancelBackgroundTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await finder.OwnAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!BackgroundTaskStatuses.IsFinal(task.Status))
        {
            var now = time.GetUtcNow().UtcDateTime;
            task.CancelRequestedAt = now;
            if (string.Equals(task.Status, BackgroundTaskStatuses.Pending, StringComparison.Ordinal))
            {
                task.Status = BackgroundTaskStatuses.Cancelled;
                task.FinishedAt = now;
                task.ExpiresAt = now.AddDays(options.Value.RetentionDays);
            }

            await ledger.AppendAsync(PlatformScaleAudit.Entry(PlatformScaleAudit.CancelRequested, task.Id), cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<BackgroundTaskDto>(task);
    }
}
