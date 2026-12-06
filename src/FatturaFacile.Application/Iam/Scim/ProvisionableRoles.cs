// <copyright file="ProvisionableRoles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// The tenant roles an identity provider may assign through SCIM. The owner role is never provisioned.
/// </summary>
public static class ProvisionableRoles
{
    /// <summary>
    /// The role given to a provisioned user when no group maps to another one.
    /// </summary>
    public const string Default = TenantRoles.Member;

    /// <summary>
    /// Gets every provisionable role.
    /// </summary>
    public static IReadOnlyList<string> All { get; } =
        [TenantRoles.Admin, TenantRoles.Accountant, TenantRoles.AccountantReadonly, TenantRoles.ExternalFiduciary, TenantRoles.Member];

    /// <summary>
    /// Determines whether a role can be provisioned.
    /// </summary>
    /// <param name="role">The role key.</param>
    /// <returns><see langword="true"/> when the role is provisionable.</returns>
    public static bool IsProvisionable(string? role) => role is not null && All.Contains(role, StringComparer.Ordinal);
}
