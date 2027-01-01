// <copyright file="MemberProblems.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// The problem codes of member management.
/// </summary>
public static class MemberProblems
{
    /// <summary>The caller tried to change their own membership.</summary>
    public const string OwnMembership = "own_membership";

    /// <summary>Only an owner may grant the owner role or change the membership of an owner.</summary>
    public const string OwnerRoleReserved = "owner_role_reserved";

    /// <summary>The account already belongs to the company.</summary>
    public const string AlreadyMember = "already_member";

    /// <summary>The account is not a member of the company.</summary>
    public const string MemberNotFound = "member_not_found";

    /// <summary>The invitation was already accepted or revoked.</summary>
    public const string InvitationClosed = "invitation_closed";
}
