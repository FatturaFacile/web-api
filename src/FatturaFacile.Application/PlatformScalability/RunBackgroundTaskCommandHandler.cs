// <copyright file="RunBackgroundTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.PlatformScalability;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Executes a claimed task, provided its owner may still access the module.</summary>
/// <param name="tasks">The tasks.</param>
/// <param name="gate">The gate.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="export">The export.</param>
/// <param name="import">The import.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="options">The options.</param>
/// <param name="time">The time.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Injected collaborators.")]
public sealed class RunBackgroundTaskCommandHandler(IRepository<BackgroundTask> tasks, IModuleAccessGate gate, ITenantProvider tenants, PlatformExportTask export, PlatformImportTask import, IAuditLedger ledger, IUnitOfWork unitOfWork, IOptions<PlatformScaleOptions> options, TimeProvider time)
    : IRequestHandler<RunBackgroundTaskCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(RunBackgroundTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(RunBackgroundTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await tasks.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (task is null || !string.Equals(task.Status, BackgroundTaskStatuses.Processing, StringComparison.Ordinal))
        {
            return false;
        }

        var isExport = string.Equals(task.Type, BackgroundTaskTypes.Export, StringComparison.Ordinal);
        var target = isExport ? string.Empty : task.Type[BackgroundTaskTypes.ImportPrefix.Length..];
        var module = isExport ? export.ModuleOf(task) : BackgroundTaskTypes.ImportModule(target);
        var level = isExport ? ModuleAccessLevel.Read : ModuleAccessLevel.Write;
        if (!await gate.AllowsAsync(task.UserId, tenants.TenantId, module, level, cancellationToken).ConfigureAwait(false))
        {
            throw PlatformScaleErrors.ModuleDenied();
        }

        var completed = isExport
            ? await export.RunAsync(task, cancellationToken).ConfigureAwait(false)
            : await import.RunAsync(task, cancellationToken).ConfigureAwait(false);
        var now = time.GetUtcNow().UtcDateTime;
        task.Status = completed ? BackgroundTaskStatuses.Completed : BackgroundTaskStatuses.Cancelled;
        task.Progress = completed ? 100 : task.Progress;
        task.FinishedAt = now;
        task.ExpiresAt = now.AddDays(options.Value.RetentionDays);
        await ledger.AppendAsync(PlatformScaleAudit.Entry(completed ? PlatformScaleAudit.Completed : PlatformScaleAudit.CancelRequested, task.Id), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
