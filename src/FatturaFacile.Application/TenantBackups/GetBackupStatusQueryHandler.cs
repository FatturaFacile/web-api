// <copyright file="GetBackupStatusQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TenantBackups;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Handles <see cref="GetBackupStatusQuery"/>: "never" without a completed backup, "failing" when the last attempt failed after the
/// last success (or without one), "stale" when the last success is older than the recovery point objective, otherwise "ok".
/// </summary>
/// <param name="backups">The backups.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The backup settings.</param>
public sealed class GetBackupStatusQueryHandler(IRepository<TenantBackup> backups, IDateTimeProvider clock, IOptions<BackupOptions> options)
    : IRequestHandler<GetBackupStatusQuery, BackupStatusDto>
{
    /// <summary>The state of a tenant that never completed a backup.</summary>
    public const string Never = "never";

    /// <summary>The state of a tenant whose last attempt failed.</summary>
    public const string Failing = "failing";

    /// <summary>The state of a tenant whose last backup is older than the recovery point objective.</summary>
    public const string Stale = "stale";

    /// <summary>The state of a tenant whose backups are up to date.</summary>
    public const string Ok = "ok";

    /// <inheritdoc/>
    public Task<BackupStatusDto> Handle(GetBackupStatusQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static string StateOf(TenantBackup? lastCompleted, TenantBackup? lastFailed, int? ageHours, int rpoHours) =>
        lastCompleted switch
        {
            null => lastFailed is null ? Never : Failing,
            _ when ageHours > rpoHours => Stale,
            _ => lastFailed is not null && lastFailed.CreatedAt > lastCompleted.CompletedAt ? Failing : Ok,
        };

    private async Task<BackupStatusDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var all = await backups.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var settings = options.Value;
        var lastCompleted = all.Where(b => b.IsCompleted).OrderByDescending(b => b.CompletedAt).FirstOrDefault();
        var lastFailed = all.Where(b => string.Equals(b.Status, TenantBackupStatuses.Failed, StringComparison.Ordinal))
            .OrderByDescending(b => b.CreatedAt).FirstOrDefault();
        int? ageHours = lastCompleted?.CompletedAt is { } completedAt ? (int)Math.Floor((clock.UtcNow - completedAt).TotalHours) : null;
        var state = StateOf(lastCompleted, lastFailed, ageHours, settings.RpoHours);
        var pending = all.Count(b => string.Equals(b.Status, TenantBackupStatuses.Pending, StringComparison.Ordinal)
            || string.Equals(b.Status, TenantBackupStatuses.Processing, StringComparison.Ordinal));
        return new BackupStatusDto(
            state,
            lastCompleted?.CompletedAt,
            lastCompleted?.FileSizeBytes,
            ageHours,
            lastFailed?.CreatedAt,
            lastFailed?.ErrorMessage,
            pending,
            all.Count(b => b.IsCompleted),
            settings.RpoHours,
            settings.RtoMinutes,
            settings.Retention,
            settings.EncryptionEnabled);
    }
}
