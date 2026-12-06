// <copyright file="ScimPatchGroupCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="ScimPatchGroupCommand"/>.
/// </summary>
/// <param name="mappings">The mapping repository.</param>
/// <param name="assembler">The group assembler.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="logger">The provisioning log.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ScimPatchGroupCommandHandler(
    IRepository<ScimGroupMapping> mappings,
    ScimGroupAssembler assembler,
    ITenantProvider tenantProvider,
    ScimProvisioningLogger logger,
    IUnitOfWork unitOfWork) : IRequestHandler<ScimPatchGroupCommand, ScimGroupResource>
{
    /// <inheritdoc/>
    public Task<ScimGroupResource> Handle(ScimPatchGroupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScimGroupResource> HandleCoreAsync(ScimPatchGroupCommand request, CancellationToken cancellationToken)
    {
        var tenantId = ScimTenantGuard.Require(tenantProvider);
        var mapping = await mappings.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("Group", request.Id);
        var changes = ScimGroupMemberChanges.From(request.Operations);
        var add = changes.Add.ToList();
        var remove = changes.Remove.ToList();
        if (changes.Replace is { } replacement)
        {
            var current = await assembler.AssembleAsync(tenantId, mapping, cancellationToken).ConfigureAwait(false);
            remove.AddRange(current.Members.Select(m => m.Id).Except(replacement));
            add.AddRange(replacement);
        }

        await assembler.ApplyMembersAsync(tenantId, mapping, add, remove, cancellationToken).ConfigureAwait(false);
        await logger.RecordAsync(ScimLogStatuses.GroupResource, "patch", success: true, mapping.Id.ToString(), mapping.GroupName, error: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(tenantId, mapping, cancellationToken).ConfigureAwait(false);
    }
}
