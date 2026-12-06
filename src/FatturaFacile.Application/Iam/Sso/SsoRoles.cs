// <copyright file="SsoRoles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// The tenant roles an identity provider is allowed to assign (the owner role is never granted by a provider).
/// </summary>
public static class SsoRoles
{
    /// <summary>
    /// Gets the roles that role mappings and the default role can point to.
    /// </summary>
    public static IReadOnlyList<string> Assignable { get; } =
    [
        TenantRoles.Admin,
        TenantRoles.Accountant,
        TenantRoles.AccountantReadonly,
        TenantRoles.ExternalFiduciary,
        TenantRoles.Member,
    ];

    /// <summary>
    /// Determines whether a role can be assigned by a provider.
    /// </summary>
    /// <param name="role">The role key.</param>
    /// <returns><see langword="true"/> when the role is assignable.</returns>
    public static bool IsAssignable(string? role) => role is not null && Assignable.Contains(role, StringComparer.Ordinal);
}
