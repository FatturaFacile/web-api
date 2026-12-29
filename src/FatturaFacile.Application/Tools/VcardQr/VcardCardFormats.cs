// <copyright file="VcardCardFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.VcardQr;

/// <summary>How the business cards are printed.</summary>
public static class VcardCardFormats
{
    /// <summary>Ten cards with crop marks on an A4 sheet.</summary>
    public const string Sheet = "sheet";

    /// <summary>One page of 85 x 55 mm, for a print shop.</summary>
    public const string Card = "card";
}
