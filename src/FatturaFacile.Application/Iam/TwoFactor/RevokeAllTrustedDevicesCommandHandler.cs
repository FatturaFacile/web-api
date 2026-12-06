// <copyright file="RevokeAllTrustedDevicesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Handles <see cref="RevokeAllTrustedDevicesCommand"/>.
/// </summary>
/// <param name="currentUser">The current user.</param>
/// <param name="devices">The trusted device repository.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeAllTrustedDevicesCommandHandler(
    ICurrentUserService currentUser,
    IRepository<TrustedDevice> devices,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<RevokeAllTrustedDevicesCommand, int>
{
    /// <inheritdoc/>
    public Task<int> Handle(RevokeAllTrustedDevicesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<int> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var rows = await devices.ListAsync(d => d.UserId == userId, cancellationToken).ConfigureAwait(false);
        foreach (var device in rows)
        {
            devices.Remove(device);
        }

        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.TrustedDevicesRevoked, SubjectUserId = userId }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rows.Count;
    }
}
