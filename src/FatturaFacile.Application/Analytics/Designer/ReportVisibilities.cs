// <copyright file="ReportVisibilities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Who sees a designed report.</summary>
public static class ReportVisibilities
{
    /// <summary>The owner, and the users it is shared with.</summary>
    public const string Private = "private";

    /// <summary>The members with one of the chosen roles too.</summary>
    public const string RoleShared = "role_shared";

    /// <summary>The whole company.</summary>
    public const string TenantPublic = "tenant_public";

    /// <summary>Gets all of them.</summary>
    public static IReadOnlyList<string> All { get; } = [Private, RoleShared, TenantPublic];
}
