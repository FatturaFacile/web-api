// <copyright file="CrmAccountStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The statuses of a CRM account.</summary>
public static class CrmAccountStatuses
{
    /// <summary>The "prospect" value.</summary>
    public const string Prospect = "prospect";

    /// <summary>The "active" value.</summary>
    public const string Active = "active";

    /// <summary>The "inactive" value.</summary>
    public const string Inactive = "inactive";

    /// <summary>The "churned" value.</summary>
    public const string Churned = "churned";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Prospect, Active, Inactive, Churned];
}
