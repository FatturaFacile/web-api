// <copyright file="AccountingStandards.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.IndustrialCosting;

/// <summary>The valuation standards of the industrial cost accounting.</summary>
public static class AccountingStandards
{
    /// <summary>Swiss BAB with Swiss GAAP FER.</summary>
    public const string SwissBabFer = "CH_BAB_FER";

    /// <summary>Italian OIC 13.</summary>
    public const string ItalianOic13 = "IT_OIC13";

    /// <summary>Gets all the standards.</summary>
    public static IReadOnlyList<string> All { get; } = [SwissBabFer, ItalianOic13];
}
