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

    /// <summary>
    /// An operational notice that is not advertising. It needs no marketing consent but still honours the opt-outs, and it
    /// is only allowed for campaigns that carry their own recipient list.
    /// </summary>
    public const string Service = "service";

    /// <summary>Gets the purposes that need a consent, the only ones a segment can filter on.</summary>
    public static IReadOnlyList<string> Consented { get; } = [Marketing, Newsletter];

    /// <summary>Gets every purpose.</summary>
    public static IReadOnlyList<string> All { get; } = [Marketing, Newsletter, Service];
}
