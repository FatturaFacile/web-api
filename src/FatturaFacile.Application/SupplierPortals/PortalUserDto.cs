// <copyright file="PortalUserDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A portal user.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Name">The name.</param>
/// <param name="Email">The address.</param>
/// <param name="OrgRole">The role.</param>
/// <param name="Status">The status.</param>
/// <param name="Locale">The language.</param>
/// <param name="InvitedAt">Invitation time.</param>
/// <param name="SuspendedAt">Suspension time.</param>
/// <param name="LastLoginAt">Last sign-in.</param>
/// <param name="LastLoginIp">Last sign-in address.</param>
public sealed record PortalUserDto(Guid Id, Guid SupplierId, string Name, string Email, string OrgRole, string Status, string? Locale, DateTime? InvitedAt, DateTime? SuspendedAt, DateTime? LastLoginAt, string? LastLoginIp)
{
    /// <summary>Gets or initializes a value indicating whether a second factor is asked at sign-in.</summary>
    public bool TwoFactorEnabled { get; init; }

    /// <summary>Gets the second factor method.</summary>
    public string? TwoFactorMethod { get; init; }
}
