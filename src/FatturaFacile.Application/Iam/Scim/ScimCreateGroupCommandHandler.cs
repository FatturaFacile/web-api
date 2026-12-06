// <copyright file="ScimCreateGroupCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="ScimCreateGroupCommand"/>; a group name that is already mapped (ignoring case) is a conflict
/// (logged as a failure).
/// </summary>
/// <param name="mappings">The mapping repository.</param>
/// <param name="assembler">The group assembler.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="logger">The provisioning log.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ScimCreateGroupCommandHandler(
    IRepository<ScimGroupMapping> mappings,
    ScimGroupAssembler assembler,
    ITenantProvider tenantProvider,
    ScimProvisioningLogger logger,
    IUnitOfWork unitOfWork) : IRequestHandler<ScimCreateGroupCommand, ScimWriteResult<ScimGroupResource>>
{
    /// <summary>
    /// The failure reason of a group that already exists.
    /// </summary>
    public const string AlreadyExists = "A group with this displayName already exists.";

    /// <inheritdoc/>
    public Task<ScimWriteResult<ScimGroupResource>> Handle(ScimCreateGroupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScimWriteResult<ScimGroupResource>> HandleCoreAsync(ScimCreateGroupCommand request, CancellationToken cancellationToken)
    {
        var tenantId = ScimTenantGuard.Require(tenantProvider);
        var name = request.DisplayName!.Trim();
        var rows = await mappings.ListAsync(m => m.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        if (rows.Any(m => string.Equals(m.GroupName, name, StringComparison.OrdinalIgnoreCase)))
        {
            await logger.RecordAsync(ScimLogStatuses.GroupResource, "create", success: false, resourceId: null, name, AlreadyExists, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return new ScimWriteResult<ScimGroupResource>(Resource: null, Conflict: true);
        }

        var mapping = new ScimGroupMapping(name, ProvisionableRoles.Default);
        mapping.AssignTenant(tenantId);
        await mappings.AddAsync(mapping, cancellationToken).ConfigureAwait(false);
        await assembler.ApplyMembersAsync(tenantId, mapping, request.MemberIds, [], cancellationToken).ConfigureAwait(false);
        await logger.RecordAsync(ScimLogStatuses.GroupResource, "create", success: true, mapping.Id.ToString(), name, error: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ScimWriteResult<ScimGroupResource>(await assembler.AssembleAsync(tenantId, mapping, cancellationToken).ConfigureAwait(false), Conflict: false);
    }
}
