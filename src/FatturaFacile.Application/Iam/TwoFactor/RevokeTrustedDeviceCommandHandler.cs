// <copyright file="RevokeTrustedDeviceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Handles <see cref="RevokeTrustedDeviceCommand"/>: a device of another user is a 404.
/// </summary>
/// <param name="currentUser">The current user.</param>
/// <param name="devices">The trusted device repository.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeTrustedDeviceCommandHandler(
    ICurrentUserService currentUser,
    IRepository<TrustedDevice> devices,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<RevokeTrustedDeviceCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(RevokeTrustedDeviceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var device = await devices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (device is null || device.UserId != userId)
        {
            throw EntityNotFoundException.For(nameof(TrustedDevice), id);
        }

        devices.Remove(device);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.TrustedDeviceRevoked, SubjectUserId = userId }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
