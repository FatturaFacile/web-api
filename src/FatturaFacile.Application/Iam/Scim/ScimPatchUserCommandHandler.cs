// <copyright file="ScimPatchUserCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="ScimPatchUserCommand"/>: the operations are applied to the current attributes and the result
/// replaces the user (the role is not touched).
/// </summary>
/// <param name="directory">The user directory.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="logger">The provisioning log.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ScimPatchUserCommandHandler(
    IScimUserDirectory directory,
    ITenantProvider tenantProvider,
    ScimProvisioningLogger logger,
    IUnitOfWork unitOfWork) : IRequestHandler<ScimPatchUserCommand, ScimUserResource>
{
    /// <inheritdoc/>
    public Task<ScimUserResource> Handle(ScimPatchUserCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScimUserResource> HandleCoreAsync(ScimPatchUserCommand request, CancellationToken cancellationToken)
    {
        var tenantId = ScimTenantGuard.Require(tenantProvider);
        var current = await directory.FindAsync(tenantId, request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("User", request.Id);
        var patched = ScimUserPatcher.Apply(new ScimUserDraft(current.UserName, current.Email, current.DisplayName, current.Active), request.Operations);
        if (string.IsNullOrWhiteSpace(patched.UserName) || !patched.UserName.Contains('@', StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField("userName", "The userName must be an e-mail address.");
        }

        var user = await directory.ReplaceAsync(tenantId, request.Id, patched, cancellationToken).ConfigureAwait(false)
            ?? throw new BadRequestException("scim_user_unavailable", "The user cannot be updated.");
        await logger.RecordAsync(ScimLogStatuses.UserResource, "patch", success: true, user.Id.ToString(), user.DisplayName, error: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return user;
    }
}
