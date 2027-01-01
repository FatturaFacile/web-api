// <copyright file="ListTenantInvitationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Settings.Invitations;

/// <summary>
/// Handles <see cref="ListTenantInvitationsQuery"/>.
/// </summary>
/// <param name="invitations">The invitations.</param>
/// <param name="desk">The invitation desk.</param>
/// <param name="tenantProvider">The current company.</param>
public sealed class ListTenantInvitationsQueryHandler(IRepository<TenantInvitation> invitations, TenantInvitationDesk desk, ITenantProvider tenantProvider)
    : IRequestHandler<ListTenantInvitationsQuery, IReadOnlyList<TenantInvitationDto>>
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<TenantInvitationDto>> Handle(ListTenantInvitationsQuery request, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var rows = await invitations.ListAsync(i => i.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var result = new List<TenantInvitationDto>();
        foreach (var invitation in rows.OrderByDescending(i => i.CreatedAt))
        {
            result.Add(await desk.DescribeAsync(invitation, cancellationToken).ConfigureAwait(false));
        }

        return result;
    }
}
