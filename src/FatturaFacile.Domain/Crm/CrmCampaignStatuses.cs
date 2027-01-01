// <copyright file="CrmCampaignStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The statuses of a campaign.</summary>
public static class CrmCampaignStatuses
{
    /// <summary>The "planned" value.</summary>
    public const string Planned = "planned";

    /// <summary>The "active" value.</summary>
    public const string Active = "active";

    /// <summary>The "completed" value.</summary>
    public const string Completed = "completed";

    /// <summary>The "cancelled" value.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Planned, Active, Completed, Cancelled];
}
