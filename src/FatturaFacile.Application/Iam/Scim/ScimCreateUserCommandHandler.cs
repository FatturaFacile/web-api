// <copyright file="ScimCreateUserCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="ScimCreateUserCommand"/>; a user that already is a member is a conflict (logged as a failure).
/// </summary>
/// <param name="directory">The user directory.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="logger">The provisioning log.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ScimCreateUserCommandHandler(
    IScimUserDirectory directory,
    ITenantProvider tenantProvider,
    ScimProvisioningLogger logger,
    IUnitOfWork unitOfWork) : IRequestHandler<ScimCreateUserCommand, ScimWriteResult<ScimUserResource>>
{
    /// <summary>
    /// The failure reason of a user that already is a member.
    /// </summary>
    public const string AlreadyExists = "A user with this userName already exists.";

    /// <inheritdoc/>
    public Task<ScimWriteResult<ScimUserResource>> Handle(ScimCreateUserCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.User, cancellationToken);
    }

    private async Task<ScimWriteResult<ScimUserResource>> HandleCoreAsync(ScimUserDraft draft, CancellationToken cancellationToken)
    {
        var tenantId = ScimTenantGuard.Require(tenantProvider);
        var created = await directory.CreateAsync(tenantId, draft, cancellationToken).ConfigureAwait(false);
        await logger.RecordAsync(
            ScimLogStatuses.UserResource,
            "create",
            created is not null,
            created?.Id.ToString(),
            created?.DisplayName ?? draft.UserName,
            created is null ? AlreadyExists : null,
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ScimWriteResult<ScimUserResource>(created, Conflict: created is null);
    }
}
