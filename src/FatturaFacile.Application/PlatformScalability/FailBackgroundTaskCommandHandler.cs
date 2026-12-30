// <copyright file="FailBackgroundTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.PlatformScalability;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Records the failure of a running task.</summary>
/// <param name="tasks">The tasks.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="options">The options.</param>
/// <param name="time">The time.</param>
public sealed class FailBackgroundTaskCommandHandler(IRepository<BackgroundTask> tasks, IAuditLedger ledger, IOptions<PlatformScaleOptions> options, TimeProvider time)
    : IRequestHandler<FailBackgroundTaskCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(FailBackgroundTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(FailBackgroundTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await tasks.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (task is null || !string.Equals(task.Status, BackgroundTaskStatuses.Processing, StringComparison.Ordinal))
        {
            return false;
        }

        var now = time.GetUtcNow().UtcDateTime;
        task.Status = BackgroundTaskStatuses.Failed;
        task.ErrorCode = request.Code;
        task.ErrorMessage = request.Message;
        task.FinishedAt = now;
        task.ExpiresAt = now.AddDays(options.Value.RetentionDays);
        await ledger.AppendAsync(PlatformScaleAudit.Entry(PlatformScaleAudit.Failed, task.Id), cancellationToken).ConfigureAwait(false);
        return true;
    }
}
