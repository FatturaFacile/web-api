// <copyright file="MembershipMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Shapes a membership.</summary>
public static class MembershipMapping
{
    /// <summary>Shapes a membership with its type and year.</summary>
    /// <param name="membership">The membership.</param>
    /// <param name="type">The type, when loaded.</param>
    /// <param name="year">The year, when loaded.</param>
    /// <returns>The shaped record.</returns>
    public static MembershipDto ToDto(AssociationMembership membership, AssociationMembershipType? type = null, AssociationYear? year = null)
    {
        ArgumentNullException.ThrowIfNull(membership);
        return new MembershipDto(
            membership.Id,
            membership.MemberId,
            membership.YearId,
            membership.MembershipTypeId,
            membership.Status,
            membership.CardNumber,
            membership.IssuedOn,
            membership.ValidFrom,
            membership.ValidTo,
            membership.RenewedFromId,
            membership.CeasedOn,
            membership.StatusReason,
            type is null ? null : new MembershipReferenceDto(type.Id, type.Code, type.Name),
            year is null ? null : new MembershipReferenceDto(year.Id, year.Code, year.Name));
    }
}
