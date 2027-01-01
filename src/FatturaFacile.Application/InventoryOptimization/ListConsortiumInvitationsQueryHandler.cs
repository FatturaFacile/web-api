// <copyright file="ListConsortiumInvitationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The list consortium invitations query handler.</summary>
/// <param name="members">The members.</param>
/// <param name="consortia">The consortia.</param>
/// <param name="views">The views.</param>
/// <param name="tenantProvider">The tenant provider.</param>
public sealed class ListConsortiumInvitationsQueryHandler(
    ICrossTenantReader<ConsortiumMember> members,
    ICrossTenantReader<PurchasingConsortium> consortia,
    ConsortiumViews views,
    ITenantProvider tenantProvider) : IRequestHandler<ListConsortiumInvitationsQuery, IReadOnlyList<ConsortiumMemberDto>>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<IReadOnlyList<ConsortiumMemberDto>> Handle(ListConsortiumInvitationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<ConsortiumMemberDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var company = tenantProvider.TenantId.GetValueOrDefault();
        var mine = await members.ListAsync(m => m.MemberTenantId == company && !m.IsCoordinator, cancellationToken).ConfigureAwait(false);
        var ids = mine.Select(m => m.ConsortiumId).Distinct().ToArray();
        var found = (await consortia.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var names = await views.NamesAsync([company], cancellationToken).ConfigureAwait(false);
        return [.. mine.OrderByDescending(m => m.InvitedAt).Select(m => ConsortiumViews.Member(m, found.GetValueOrDefault(m.ConsortiumId), names))];
    }
}
