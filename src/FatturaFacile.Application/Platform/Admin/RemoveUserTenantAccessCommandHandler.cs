// <copyright file="RemoveUserTenantAccessCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Handles <see cref="RemoveUserTenantAccessCommand"/>: a user without membership is left as is; the last active owner
/// cannot be removed (409).
/// </summary>
/// <param name="directory">The platform directory.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="memberships">The membership repository.</param>
/// <param name="reader">The access reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveUserTenantAccessCommandHandler(
    IPlatformAdminDirectory directory,
    IRepository<Tenant> tenants,
    IRepository<TenantMembership> memberships,
    UserTenantAccessReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<RemoveUserTenantAccessCommand, IReadOnlyList<UserTenantAccessDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<UserTenantAccessDto>> Handle(RemoveUserTenantAccessCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<UserTenantAccessDto>> HandleCoreAsync(RemoveUserTenantAccessCommand command, CancellationToken cancellationToken)
    {
        _ = await directory.FindUserAsync(command.UserId, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(AdminErrors.UserNotFound, "The user does not exist.", parameters: null);
        _ = await tenants.GetByIdAsync(command.TenantId, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(AdminErrors.TenantNotFound, "The company does not exist.", parameters: null);

        var members = await memberships.ListAsync(m => m.TenantId == command.TenantId, cancellationToken).ConfigureAwait(false);
        var membership = members.FirstOrDefault(m => m.UserId == command.UserId);
        if (membership is not null)
        {
            if (membership.IsOwner)
            {
                OwnerGuard.EnsureAnotherOwner(members, command.UserId);
            }

            memberships.Remove(membership);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await reader.TenantsOfAsync(command.UserId, cancellationToken).ConfigureAwait(false);
    }
}
