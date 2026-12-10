// <copyright file="PriceIndexTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RecurringContracts;

/// <summary>
/// The price indices a clause or a published rate can follow.
/// </summary>
public static class PriceIndexTypes
{
    /// <summary>The value "none".</summary>
    public const string None = "none";

    /// <summary>The value "istat_foi".</summary>
    public const string IstatFoi = "istat_foi";

    /// <summary>The value "swiss_ipc".</summary>
    public const string SwissIpc = "swiss_ipc";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [None, IstatFoi, SwissIpc];

    /// <summary>Gets the indices that have published rates (every index but "none").</summary>
    public static IReadOnlyList<string> Published { get; } = [IstatFoi, SwissIpc];
}
