// <copyright file="ScimDeleteUserCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="ScimDeleteUserCommand"/> (404 for an account that is not a member of the tenant).
/// </summary>
/// <param name="directory">The user directory.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="logger">The provisioning log.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ScimDeleteUserCommandHandler(
    IScimUserDirectory directory,
    ITenantProvider tenantProvider,
    ScimProvisioningLogger logger,
    IUnitOfWork unitOfWork) : IRequestHandler<ScimDeleteUserCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(ScimDeleteUserCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var tenantId = ScimTenantGuard.Require(tenantProvider);
        if (!await directory.RemoveAsync(tenantId, id, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For("User", id);
        }

        await logger.RecordAsync(ScimLogStatuses.UserResource, "delete", success: true, id.ToString(), resourceName: null, error: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
