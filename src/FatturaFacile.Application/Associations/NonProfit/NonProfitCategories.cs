// <copyright file="NonProfitCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>The default membership categories and fund templates of a non-profit body.</summary>
public static class NonProfitCategories
{
    /// <summary>Gets the categories with their voting right and whether they are free of charge.</summary>
    public static IReadOnlyList<(string Code, bool Voting, bool FeeFree)> All { get; } =
    [
        ("ACTIVE", true, false),
        ("YOUTH", true, false),
        ("HONORARY", false, true),
        ("FAMILY", true, false),
        ("CORPORATE_SPONSOR", false, false),
    ];

    /// <summary>Gets the fund templates with their type.</summary>
    public static IReadOnlyList<(string Code, string FundType)> Funds { get; } =
    [
        ("EMERGENCY", "board_designated"),
        ("BUILDING", "temporarily_restricted"),
        ("YOUTH_PROGRAMME", "temporarily_restricted"),
    ];
}
