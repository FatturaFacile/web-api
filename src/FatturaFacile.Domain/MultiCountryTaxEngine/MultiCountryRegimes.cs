// <copyright file="MultiCountryRegimes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.MultiCountryTaxEngine;

/// <summary>The tax regimes the resolution produces.</summary>
public static class MultiCountryRegimes
{
    /// <summary>The domestic regime.</summary>
    public const string Domestic = "DOMESTIC";

    /// <summary>The One Stop Shop.</summary>
    public const string Oss = "OSS";

    /// <summary>The Import One Stop Shop.</summary>
    public const string Ioss = "IOSS";

    /// <summary>The Swiss mail-order rule.</summary>
    public const string SwissMailOrder = "CH_MAIL_ORDER";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Domestic, Oss, Ioss, SwissMailOrder];
}
