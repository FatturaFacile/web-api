// <copyright file="IntrastatSections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Intrastat;

/// <summary>The sections of an INTRASTAT declaration.</summary>
public static class IntrastatSections
{
    /// <summary>Goods (dispatches or arrivals).</summary>
    public const int Goods = 1;

    /// <summary>Corrections of the goods of earlier periods.</summary>
    public const int GoodsCorrections = 2;

    /// <summary>Services.</summary>
    public const int Services = 3;

    /// <summary>Corrections of the services of earlier periods.</summary>
    public const int ServicesCorrections = 4;

    /// <summary>Gets the sections.</summary>
    public static IReadOnlyList<int> All { get; } = [Goods, GoodsCorrections, Services, ServicesCorrections];
}
