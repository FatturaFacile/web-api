// <copyright file="CampaignPurposes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Communication;

/// <summary>Why a campaign writes; it decides which consent is needed.</summary>
public static class CampaignPurposes
{
    /// <summary>Marketing.</summary>
    public const string Marketing = "marketing";

    /// <summary>Newsletter.</summary>
    public const string Newsletter = "newsletter";

    /// <summary>Gets every purpose.</summary>
    public static IReadOnlyList<string> All { get; } = [Marketing, Newsletter];
}
