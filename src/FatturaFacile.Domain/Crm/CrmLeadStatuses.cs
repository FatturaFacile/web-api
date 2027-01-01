// <copyright file="CrmLeadStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The statuses of a lead.</summary>
public static class CrmLeadStatuses
{
    /// <summary>The "new" value.</summary>
    public const string New = "new";

    /// <summary>The "contacting" value.</summary>
    public const string Contacting = "contacting";

    /// <summary>The "engaged" value.</summary>
    public const string Engaged = "engaged";

    /// <summary>The "qualified" value.</summary>
    public const string Qualified = "qualified";

    /// <summary>The "disqualified" value.</summary>
    public const string Disqualified = "disqualified";

    /// <summary>The "converted" value.</summary>
    public const string Converted = "converted";

    /// <summary>The "archived" value.</summary>
    public const string Archived = "archived";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [New, Contacting, Engaged, Qualified, Disqualified, Converted, Archived];
}
