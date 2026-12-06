// <copyright file="ScimGetGroupQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="ScimGetGroupQuery"/>.
/// </summary>
/// <param name="mappings">The mapping repository.</param>
/// <param name="assembler">The group assembler.</param>
/// <param name="tenantProvider">The tenant context.</param>
public sealed class ScimGetGroupQueryHandler(IRepository<ScimGroupMapping> mappings, ScimGroupAssembler assembler, ITenantProvider tenantProvider)
    : IRequestHandler<ScimGetGroupQuery, ScimGroupResource>
{
    /// <inheritdoc/>
    public Task<ScimGroupResource> Handle(ScimGetGroupQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<ScimGroupResource> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var tenantId = ScimTenantGuard.Require(tenantProvider);
        var mapping = await mappings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("Group", id);
        return await assembler.AssembleAsync(tenantId, mapping, cancellationToken).ConfigureAwait(false);
    }
}
