// <copyright file="GetSyncDeltaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Mobile.Devices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Mobile.Sync;

/// <summary>
/// Handles <see cref="GetSyncDeltaCommand"/>: an unknown entity is a 404, one the user may not read a 403; the records come from
/// <see cref="IMobileSyncReader"/>, deleted ones as identifiers only.
/// </summary>
/// <param name="reader">The reader of the records.</param>
/// <param name="access">The access rules of the sync.</param>
/// <param name="resolver">The resolver of the current device.</param>
/// <param name="manifests">The offline cache manifests.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The mobile settings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetSyncDeltaCommandHandler(
    IMobileSyncReader reader,
    MobileSyncAccess access,
    CurrentDeviceResolver resolver,
    IRepository<MobileOfflineCacheManifest> manifests,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IOptions<MobileOptions> options,
    IUnitOfWork unitOfWork) : IRequestHandler<GetSyncDeltaCommand, MobileSyncDelta>
{
    /// <summary>The code of the problem of an entity the sync does not offer.</summary>
    public const string UnknownEntityCode = "unknown_entity";

    /// <summary>The code of the problem of an entity the user may not read.</summary>
    public const string SyncForbiddenCode = "sync_forbidden";

    /// <inheritdoc/>
    public Task<MobileSyncDelta> Handle(GetSyncDeltaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static MobileSyncCursor? Decode(string? text) =>
        MobileSyncCursor.TryDecode(text, out var cursor) ? cursor : null;

    private async Task<MobileSyncDelta> HandleCoreAsync(GetSyncDeltaCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["entity"] = request.Entity };
        var entry = MobileSyncCatalog.Find(request.Entity)
            ?? throw new EntityNotFoundException(UnknownEntityCode, $"Entity '{request.Entity}' is not available for offline sync.", parameters);
        if (!await access.AllowsAsync(entry, cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException(SyncForbiddenCode, $"You are not allowed to sync '{request.Entity}'.", parameters);
        }

        var serverTime = clock.UtcNow;
        var limit = Math.Clamp(request.Limit ?? options.Value.SyncPageSize, 1, GetSyncDeltaCommandValidator.MaxLimit);
        var since = request.UpdatedSince is { } instant ? DateTime.SpecifyKind(instant, DateTimeKind.Utc) : (DateTime?)null;
        var batch = await reader.ReadAsync(new MobileSyncQuery(entry.Name, userId, since, Decode(request.Cursor), limit), cancellationToken).ConfigureAwait(false);

        var data = batch.Rows.Where(r => !r.IsDeleted).Select(r => r.Fields).ToList();
        var deleted = batch.Rows.Where(r => r.IsDeleted).Select(r => r.Id).ToList();
        var last = batch.Rows.LastOrDefault();
        var next = batch.HasMore && last is not null ? new MobileSyncCursor(last.UpdatedAt, last.Id).Encode() : null;
        if (!batch.HasMore)
        {
            await RecordPassAsync(entry.Name, serverTime, cancellationToken).ConfigureAwait(false);
        }

        return new MobileSyncDelta(data, deleted, next, serverTime.ToString("O", CultureInfo.InvariantCulture), batch.HasMore);
    }

    private async Task RecordPassAsync(string entity, DateTime serverTime, CancellationToken cancellationToken)
    {
        var device = await resolver.FindAsync(cancellationToken).ConfigureAwait(false);
        if (device is null)
        {
            return;
        }

        var row = (await manifests.ListAsync(m => m.MobileDeviceSessionId == device.Id && m.EntityName == entity, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (row is null)
        {
            row = new MobileOfflineCacheManifest { MobileDeviceSessionId = device.Id, EntityName = entity, LastSyncedAt = serverTime };
            row.AssignTenant(device.TenantId);
            await manifests.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            row.LastSyncedAt = serverTime;
            manifests.Update(row);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
