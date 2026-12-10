// <copyright file="ListUserTenantAccessQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Handles <see cref="ListUserTenantAccessQuery"/>: an unknown user is a 404.
/// </summary>
/// <param name="directory">The platform directory.</param>
/// <param name="reader">The access reader.</param>
public sealed class ListUserTenantAccessQueryHandler(IPlatformAdminDirectory directory, UserTenantAccessReader reader)
    : IRequestHandler<ListUserTenantAccessQuery, IReadOnlyList<UserTenantAccessDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<UserTenantAccessDto>> Handle(ListUserTenantAccessQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<UserTenantAccessDto>> HandleCoreAsync(ListUserTenantAccessQuery request, CancellationToken cancellationToken)
    {
        _ = await directory.FindUserAsync(request.UserId, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(AdminErrors.UserNotFound, "The user does not exist.", parameters: null);
        return await reader.TenantsOfAsync(request.UserId, cancellationToken).ConfigureAwait(false);
    }
}
