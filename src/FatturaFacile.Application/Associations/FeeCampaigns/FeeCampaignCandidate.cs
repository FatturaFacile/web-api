// <copyright file="FeeCampaignCandidate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>A member a campaign can charge, with the membership and the plan of its type.</summary>
/// <param name="Member">The member.</param>
/// <param name="Membership">The membership.</param>
/// <param name="Type">The membership type.</param>
/// <param name="Plan">The fee plan of the type.</param>
public sealed record FeeCampaignCandidate(
    AssociationMember Member,
    AssociationMembership Membership,
    AssociationMembershipType Type,
    AssociationFeePlan? Plan);
