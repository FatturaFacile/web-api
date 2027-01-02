// <copyright file="PortalUserMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Describes portal users.</summary>
public static class PortalUserMapping
{
    /// <summary>The view of a portal user.</summary>
    /// <param name="user">The user.</param>
    /// <returns>The view.</returns>
    public static PortalUserDto ToDto(SupplierPortalUser user)
    {
        ArgumentNullException.ThrowIfNull(user);
        return new(user.Id, user.SupplierId, user.Name, user.Email, user.OrgRole, user.Status, user.Locale, user.InvitedAt, user.SuspendedAt, user.LastLoginAt, user.LastLoginIp)
        {
            TwoFactorEnabled = user.TwoFactorEnabled,
            TwoFactorMethod = user.TwoFactorMethod,
        };
    }
}
