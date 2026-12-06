// <copyright file="ScimReplaceUserCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="ScimReplaceUserCommand"/> (404 for an account that is not a member of the tenant).
/// </summary>
/// <param name="directory">The user directory.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="logger">The provisioning log.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ScimReplaceUserCommandHandler(
    IScimUserDirectory directory,
    ITenantProvider tenantProvider,
    ScimProvisioningLogger logger,
    IUnitOfWork unitOfWork) : IRequestHandler<ScimReplaceUserCommand, ScimUserResource>
{
    /// <inheritdoc/>
    public Task<ScimUserResource> Handle(ScimReplaceUserCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScimUserResource> HandleCoreAsync(ScimReplaceUserCommand request, CancellationToken cancellationToken)
    {
        var tenantId = ScimTenantGuard.Require(tenantProvider);
        var user = await directory.ReplaceAsync(tenantId, request.Id, request.User, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("User", request.Id);
        await logger.RecordAsync(ScimLogStatuses.UserResource, "replace", success: true, user.Id.ToString(), user.DisplayName, error: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return user;
    }
}
