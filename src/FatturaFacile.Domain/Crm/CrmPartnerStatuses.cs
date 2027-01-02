// <copyright file="CrmPartnerStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The statuses of a partner.</summary>
public static class CrmPartnerStatuses
{
    /// <summary>The "prospect" value.</summary>
    public const string Prospect = "prospect";

    /// <summary>The "active" value.</summary>
    public const string Active = "active";

    /// <summary>The "suspended" value.</summary>
    public const string Suspended = "suspended";

    /// <summary>The "terminated" value.</summary>
    public const string Terminated = "terminated";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Prospect, Active, Suspended, Terminated];
}
