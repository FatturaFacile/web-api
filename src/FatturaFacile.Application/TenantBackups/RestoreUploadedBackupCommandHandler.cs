// <copyright file="RestoreUploadedBackupCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using MediatR;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Handles <see cref="RestoreUploadedBackupCommand"/>: an invalid archive is a 422 and nothing is changed.
/// </summary>
/// <param name="service">The backup service.</param>
/// <param name="restore">The restore service.</param>
/// <param name="tenant">The current company.</param>
/// <param name="user">The signed-in user.</param>
public sealed class RestoreUploadedBackupCommandHandler(TenantBackupService service, TenantRestoreService restore, ITenantProvider tenant, ICurrentUserService user)
    : IRequestHandler<RestoreUploadedBackupCommand, TenantRestoreSummary>
{
    /// <inheritdoc/>
    public Task<TenantRestoreSummary> Handle(RestoreUploadedBackupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCore(request, cancellationToken);
    }

    private Task<TenantRestoreSummary> HandleCore(RestoreUploadedBackupCommand request, CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId ?? throw new UnauthenticatedException();
        var plain = service.Unprotect(request.Content!.Value.ToArray());
        return restore.RestoreAsync(tenantId, user.UserId, plain, cancellationToken);
    }
}
