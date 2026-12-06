// <copyright file="UpsertScimGroupMappingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="UpsertScimGroupMappingCommand"/>.
/// </summary>
/// <param name="mappings">The mapping repository.</param>
/// <param name="memberships">The membership repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpsertScimGroupMappingCommandHandler(
    IRepository<ScimGroupMapping> mappings,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenantProvider,
    IUnitOfWork unitOfWork) : IRequestHandler<UpsertScimGroupMappingCommand, UpsertScimGroupMappingResult>
{
    /// <inheritdoc/>
    public Task<UpsertScimGroupMappingResult> Handle(UpsertScimGroupMappingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<UpsertScimGroupMappingResult> HandleCoreAsync(UpsertScimGroupMappingCommand request, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var name = request.GroupName!.Trim();
        var rows = await mappings.ListAsync(m => m.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var existing = rows.FirstOrDefault(m => string.Equals(m.GroupName, name, StringComparison.OrdinalIgnoreCase));
        var created = existing is null;
        if (existing is null)
        {
            existing = new ScimGroupMapping(name, request.Role!);
            existing.AssignTenant(tenantId);
            await mappings.AddAsync(existing, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            existing.Remap(request.Role!);
            mappings.Update(existing);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var count = await memberships.CountAsync(m => m.TenantId == tenantId && m.Role == existing.Role, cancellationToken).ConfigureAwait(false);
        return new UpsertScimGroupMappingResult(ScimGroupMappingDto.From(existing, count), created);
    }
}
