// <copyright file="WmsPalletBuildStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The states of a consolidated pallet.
/// </summary>
public static class WmsPalletBuildStatuses
{
    /// <summary>The pallet stands as a load unit.</summary>
    public const string Built = "built";

    /// <summary>The pallet was taken apart.</summary>
    public const string Dissolved = "dissolved";

    /// <summary>Gets all states.</summary>
    public static IReadOnlyList<string> All { get; } = [Built, Dissolved];
}
