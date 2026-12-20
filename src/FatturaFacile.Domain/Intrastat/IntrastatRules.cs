// <copyright file="IntrastatRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Intrastat;

/// <summary>The limits of the INTRASTAT data.</summary>
public static class IntrastatRules
{
    /// <summary>The first year a declaration can be made for.</summary>
    public const int FirstSupportedYear = 2010;

    /// <summary>The last year a declaration can be made for.</summary>
    public const int LastSupportedYear = 2099;

    /// <summary>The highest reference number of a declaration.</summary>
    public const int MaxReferenceNumber = 999999;
}
