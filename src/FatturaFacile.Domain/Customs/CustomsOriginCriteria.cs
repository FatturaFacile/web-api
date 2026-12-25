// <copyright file="CustomsOriginCriteria.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The origin criteria of a certificate line.</summary>
public static class CustomsOriginCriteria
{
    /// <summary>Wholly obtained.</summary>
    public const string WhollyObtained = "P";

    /// <summary>Obtained with processing.</summary>
    public const string Processed = "W";

    /// <summary>Obtained with a percentage rule.</summary>
    public const string Percentage = "Q";

    /// <summary>Obtained with a maximum share of non-originating materials.</summary>
    public const string MaxNonOriginating = "Y";

    /// <summary>Cumulation (EUR-MED).</summary>
    public const string Cumulation = "X";

    /// <summary>Gets every criterion.</summary>
    public static IReadOnlyList<string> All { get; } = [WhollyObtained, Processed, Percentage, MaxNonOriginating, Cumulation];
}
