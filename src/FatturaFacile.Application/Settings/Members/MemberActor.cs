// <copyright file="MemberActor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// The person changing memberships and the memberships of the company.
/// </summary>
/// <param name="TenantId">The company.</param>
/// <param name="UserId">The acting account.</param>
/// <param name="IsOwner">Whether the actor is an owner of the company.</param>
/// <param name="Members">Every membership of the company.</param>
public sealed record MemberActor(Guid TenantId, Guid UserId, bool IsOwner, IReadOnlyList<TenantMembership> Members)
{
    /// <summary>
    /// Finds the membership a change targets. Nobody changes their own membership (a lock-out), and only an owner touches an
    /// owner.
    /// </summary>
    /// <param name="userId">The member.</param>
    /// <returns>The membership.</returns>
    /// <exception cref="EntityNotFoundException">The user is not a member.</exception>
    /// <exception cref="ConflictException">The actor targets their own membership.</exception>
    /// <exception cref="ForbiddenAccessException">The member is an owner and the actor is not.</exception>
    public TenantMembership RequireChangeable(Guid userId)
    {
        var member = Members.FirstOrDefault(m => m.UserId == userId)
            ?? throw new EntityNotFoundException(MemberProblems.MemberNotFound, "The user is not a member of this company.", parameters: null);
        if (userId == UserId)
        {
            throw new ConflictException(MemberProblems.OwnMembership, "You cannot change your own membership.");
        }

        EnsureMayChange(member);
        return member;
    }

    /// <summary>
    /// Refuses the owner role when the actor is not an owner.
    /// </summary>
    /// <param name="role">The role to grant.</param>
    /// <exception cref="ForbiddenAccessException">The actor is not an owner.</exception>
    public void EnsureMayGrant(string role)
    {
        if (!IsOwner && string.Equals(role, TenantRoles.Owner, StringComparison.Ordinal))
        {
            throw new ForbiddenAccessException(MemberProblems.OwnerRoleReserved, "Only an owner can grant the owner role.");
        }
    }

    private void EnsureMayChange(TenantMembership member)
    {
        if (member.IsOwner && !IsOwner)
        {
            throw new ForbiddenAccessException(MemberProblems.OwnerRoleReserved, "Only an owner can change the membership of an owner.");
        }
    }
}
