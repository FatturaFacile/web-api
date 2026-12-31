// <copyright file="GetMembershipQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Handles <see cref="GetMembershipQuery"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="membershipTypes">The types.</param>
/// <param name="years">The years.</param>
public sealed class GetMembershipQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationMembershipType> membershipTypes,
    IRepository<AssociationYear> years)
    : IRequestHandler<GetMembershipQuery, MembershipDto>
{
    /// <inheritdoc/>
    public Task<MembershipDto> Handle(GetMembershipQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MembershipDto> HandleCoreAsync(GetMembershipQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var membership = await memberships.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Membership not found.");
        var type = await membershipTypes.GetByIdAsync(membership.MembershipTypeId, cancellationToken).ConfigureAwait(false);
        var year = await years.GetByIdAsync(membership.YearId, cancellationToken).ConfigureAwait(false);
        return MembershipMapping.ToDto(membership, type, year);
    }
}
