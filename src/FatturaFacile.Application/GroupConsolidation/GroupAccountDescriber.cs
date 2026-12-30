// <copyright file="GroupAccountDescriber.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Places an account in the statements: by the group chart, or by its nature when the chart does not know it.</summary>
public static class GroupAccountDescriber
{
    private static readonly Dictionary<string, GroupChartAccountDto> Chart = GroupChartOfAccounts.Accounts.ToDictionary(a => a.Code, StringComparer.Ordinal);

    /// <summary>Describes an account.</summary>
    /// <param name="code">The account.</param>
    /// <param name="nature">The nature the packages give it, if any.</param>
    /// <returns>The description.</returns>
    public static GroupAccountDescription Describe(string code, string? nature)
    {
        ArgumentNullException.ThrowIfNull(code);
        return Chart.TryGetValue(code, out var known)
            ? new GroupAccountDescription(known.Nature, known.Section, known.CashFlowClass, known.LabelKey)
            : ByNature(nature);
    }

    private static GroupAccountDescription ByNature(string? nature) =>
        nature switch
        {
            "liability" => new GroupAccountDescription(nature, "other_liabilities", "operating", LabelKey: null),
            "equity" => new GroupAccountDescription(nature, "equity", "financing", LabelKey: null),
            "revenue" => new GroupAccountDescription(nature, "revenue", CashFlowClass: null, LabelKey: null),
            "expense" => new GroupAccountDescription(nature, "operating_costs", CashFlowClass: null, LabelKey: null),
            _ => new GroupAccountDescription("asset", "other_assets", "operating", LabelKey: null),
        };
}
