// <copyright file="CrmAccountTiers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The tiers of a CRM account.</summary>
public static class CrmAccountTiers
{
    /// <summary>The "strategic" value.</summary>
    public const string Strategic = "strategic";

    /// <summary>The "enterprise" value.</summary>
    public const string Enterprise = "enterprise";

    /// <summary>The "mid_market" value.</summary>
    public const string MidMarket = "mid_market";

    /// <summary>The "smb" value.</summary>
    public const string Smb = "smb";

    /// <summary>The "standard" value.</summary>
    public const string Standard = "standard";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Strategic, Enterprise, MidMarket, Smb, Standard];
}
