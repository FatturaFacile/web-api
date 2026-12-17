// <copyright file="CrossBorderRegimes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>Cross-border tax regimes of the Italy-Switzerland agreement.</summary>
public static class CrossBorderRegimes
{
    /// <summary>Not a cross-border worker.</summary>
    public const string NotApplicable = "NotApplicable";

    /// <summary>Cross-border worker employed before 17 July 2023.</summary>
    public const string Old = "OldFrontaliere_Pre17July2023";

    /// <summary>Cross-border worker employed from 17 July 2023.</summary>
    public const string New = "NewFrontaliere_Post17July2023";

    /// <summary>Gets every regime.</summary>
    public static IReadOnlyList<string> All { get; } = [NotApplicable, Old, New];
}
