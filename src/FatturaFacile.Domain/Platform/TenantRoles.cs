// <copyright file="TenantRoles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// Well-known role keys of a tenant membership (column "tenant_user.role") and permission tokens used by the hybrid
/// RBAC rules.
/// </summary>
public static class TenantRoles
{
    /// <summary>
    /// The tenant owner: never locked out by an explicit deny.
    /// </summary>
    public const string Owner = "owner";

    /// <summary>
    /// A tenant administrator.
    /// </summary>
    public const string Admin = "admin";

    /// <summary>
    /// An accountant with full finance access.
    /// </summary>
    public const string Accountant = "accountant";

    /// <summary>
    /// A read-only accountant: unsafe HTTP methods are refused outside the read-only safe routes.
    /// </summary>
    public const string AccountantReadonly = "accountant_readonly";

    /// <summary>
    /// An external fiduciary with finance read access.
    /// </summary>
    public const string ExternalFiduciary = "external_fiduciary";

    /// <summary>
    /// A plain member, the default role of a new membership.
    /// </summary>
    public const string Member = "member";

    /// <summary>
    /// The wildcard: in a role list it means every member, in the permissions of a membership it grants everything.
    /// </summary>
    public const string Wildcard = "*";

    /// <summary>
    /// The prefix of an explicit deny permission ("deny:&lt;module&gt;" or "deny:&lt;module&gt;.&lt;access&gt;").
    /// </summary>
    public const string DenyPrefix = "deny:";

    /// <summary>
    /// Gets the roles that see every branch once the multi-branch scoping is in use.
    /// </summary>
    public static IReadOnlyList<string> ConsolidatedBranchRoles { get; } =
        [Owner, Admin, Accountant, AccountantReadonly, ExternalFiduciary];
}
