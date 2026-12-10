// <copyright file="OwnerGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Keeps every company with at least one active owner.
/// </summary>
public static class OwnerGuard
{
    /// <summary>
    /// Fails when the memberships of a company have no other active owner than the given user.
    /// </summary>
    /// <param name="members">The memberships of the company.</param>
    /// <param name="except">The user that stops being an owner.</param>
    /// <exception cref="ConflictException">The user is the last active owner.</exception>
    public static void EnsureAnotherOwner(IEnumerable<TenantMembership> members, Guid except)
    {
        ArgumentNullException.ThrowIfNull(members);
        if (!members.Any(m => m.UserId != except && m.IsOwner && !m.IsSuspended))
        {
            throw new ConflictException(AdminErrors.LastOwner, "A tenant needs at least one owner.");
        }
    }
}
