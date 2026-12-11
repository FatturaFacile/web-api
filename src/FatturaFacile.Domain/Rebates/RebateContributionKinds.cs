// <copyright file="RebateContributionKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The kinds of contribution a supplier owes independently from the volume.
/// </summary>
public static class RebateContributionKinds
{
    /// <summary>Marketing contribution.</summary>
    public const string Marketing = "marketing";

    /// <summary>Co-marketing contribution.</summary>
    public const string CoMarketing = "co_marketing";

    /// <summary>Catalogue listing contribution.</summary>
    public const string Listing = "listing";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Marketing, CoMarketing, Listing];
}
