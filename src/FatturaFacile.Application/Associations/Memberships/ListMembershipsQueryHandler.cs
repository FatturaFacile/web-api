// <copyright file="ListMembershipsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Handles <see cref="ListMembershipsQuery"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="membershipTypes">The types.</param>
/// <param name="grid">The grid engine.</param>
public sealed class ListMembershipsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationMembershipType> membershipTypes,
    IGridQuery grid)
    : IRequestHandler<ListMembershipsQuery, GridResult<MembershipDto>>
{
    private static readonly GridColumnMap<AssociationMembership> Columns = new GridColumnMap<AssociationMembership>()
        .Add("valid_from", x => x.ValidFrom)
        .Add("valid_to", x => x.ValidTo)
        .Add("status", x => x.Status)
        .Add("card_number", x => x.CardNumber)
        .Add("member_id", x => x.MemberId)
        .Add("year_id", x => x.YearId)
        .Add("membership_type_id", x => x.MembershipTypeId);

    /// <inheritdoc/>
    public Task<GridResult<MembershipDto>> Handle(ListMembershipsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MembershipDto>> HandleCoreAsync(ListMembershipsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var source = memberships.Query();
        if (request.YearId is { } yearId)
        {
            source = source.Where(m => m.YearId == yearId);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            source = source.Where(m => m.Status == request.Status);
        }

        if (request.MemberId is { } memberId)
        {
            source = source.Where(m => m.MemberId == memberId);
        }

        var result = await grid.ExecuteAsync(
            source.OrderByDescending(m => m.ValidTo).ThenBy(m => m.Id),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        var typeIds = result.Page?.Items.Select(m => m.MembershipTypeId).Distinct().ToList() ?? [];
        var types = typeIds.Count == 0
            ? []
            : (await membershipTypes.ListAsync(t => typeIds.Contains(t.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);
        return result.Map(m => MembershipMapping.ToDto(m, types.GetValueOrDefault(m.MembershipTypeId)));
    }
}
