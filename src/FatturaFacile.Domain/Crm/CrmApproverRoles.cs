// <copyright file="CrmApproverRoles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The roles that may approve a quote discount, from the lowest to the highest authority.</summary>
public static class CrmApproverRoles
{
    /// <summary>The "sales_manager" value.</summary>
    public const string SalesManager = "sales_manager";

    /// <summary>The "admin" value.</summary>
    public const string Admin = "admin";

    /// <summary>The "owner" value.</summary>
    public const string Owner = "owner";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [SalesManager, Admin, Owner];
}
