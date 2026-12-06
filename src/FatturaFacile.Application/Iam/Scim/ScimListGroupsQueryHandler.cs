// <copyright file="ScimListGroupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="ScimListGroupsQuery"/>.
/// </summary>
/// <param name="mappings">The mapping repository.</param>
/// <param name="assembler">The group assembler.</param>
/// <param name="tenantProvider">The tenant context.</param>
public sealed class ScimListGroupsQueryHandler(IRepository<ScimGroupMapping> mappings, ScimGroupAssembler assembler, ITenantProvider tenantProvider)
    : IRequestHandler<ScimListGroupsQuery, ScimGroupPage>
{
    /// <inheritdoc/>
    public Task<ScimGroupPage> Handle(ScimListGroupsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScimGroupPage> HandleCoreAsync(ScimListGroupsQuery request, CancellationToken cancellationToken)
    {
        var tenantId = ScimTenantGuard.Require(tenantProvider);
        var name = ScimFilter.ParseEquals(request.Filter, "displayName");
        var rows = (await mappings.ListAsync(m => m.TenantId == tenantId, cancellationToken).ConfigureAwait(false))
            .Where(m => name is null || string.Equals(m.GroupName, name, StringComparison.OrdinalIgnoreCase))
            .OrderBy(m => m.GroupName, StringComparer.OrdinalIgnoreCase)
            .ToList();
        var start = Math.Max(1, request.StartIndex);
        var page = rows.Skip(start - 1).Take(Math.Clamp(request.Count, 0, ScimListUsersQuery.MaxPageSize)).ToList();
        List<ScimGroupResource> items = [];
        foreach (var mapping in page)
        {
            items.Add(await assembler.AssembleAsync(tenantId, mapping, cancellationToken).ConfigureAwait(false));
        }

        return new ScimGroupPage(items, rows.Count, start);
    }
}
