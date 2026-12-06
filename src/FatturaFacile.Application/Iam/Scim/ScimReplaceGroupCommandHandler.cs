// <copyright file="ScimReplaceGroupCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="ScimReplaceGroupCommand"/>.
/// </summary>
/// <param name="mappings">The mapping repository.</param>
/// <param name="assembler">The group assembler.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="logger">The provisioning log.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ScimReplaceGroupCommandHandler(
    IRepository<ScimGroupMapping> mappings,
    ScimGroupAssembler assembler,
    ITenantProvider tenantProvider,
    ScimProvisioningLogger logger,
    IUnitOfWork unitOfWork) : IRequestHandler<ScimReplaceGroupCommand, ScimGroupResource>
{
    /// <inheritdoc/>
    public Task<ScimGroupResource> Handle(ScimReplaceGroupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScimGroupResource> HandleCoreAsync(ScimReplaceGroupCommand request, CancellationToken cancellationToken)
    {
        var tenantId = ScimTenantGuard.Require(tenantProvider);
        var mapping = await mappings.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("Group", request.Id);
        var current = await assembler.AssembleAsync(tenantId, mapping, cancellationToken).ConfigureAwait(false);
        var leaving = current.Members.Select(m => m.Id).Except(request.MemberIds).ToList();
        await assembler.ApplyMembersAsync(tenantId, mapping, request.MemberIds, leaving, cancellationToken).ConfigureAwait(false);
        await logger.RecordAsync(ScimLogStatuses.GroupResource, "replace", success: true, mapping.Id.ToString(), mapping.GroupName, error: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(tenantId, mapping, cancellationToken).ConfigureAwait(false);
    }
}
