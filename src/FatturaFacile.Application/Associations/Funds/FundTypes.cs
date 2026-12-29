// <copyright file="FundTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>The kinds of a fund and the directions of its movements.</summary>
public static class FundTypes
{
    /// <summary>Free money.</summary>
    public const string Unrestricted = "unrestricted";

    /// <summary>Restricted by a third party.</summary>
    public const string TemporarilyRestricted = "temporarily_restricted";

    /// <summary>Designated by the board.</summary>
    public const string BoardDesignated = "board_designated";

    /// <summary>An allocation.</summary>
    public const string Inflow = "inflow";

    /// <summary>A release.</summary>
    public const string Outflow = "outflow";

    /// <summary>Every kind of fund.</summary>
    public static readonly IReadOnlyList<string> All = [Unrestricted, TemporarilyRestricted, BoardDesignated];
}
