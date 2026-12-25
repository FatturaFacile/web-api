// <copyright file="GroupWorksheetBalances.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The arithmetic of the worksheet.</summary>
public static class GroupWorksheetBalances
{
    /// <summary>The column of the share weighted sum.</summary>
    public const string Aggregate = "aggregate";

    /// <summary>The column of the final balances.</summary>
    public const string Final = "final";

    /// <summary>The prefix of the column of an entity.</summary>
    public const string EntityPrefix = "n_";

    /// <summary>Gets the columns of the consolidation entries, in the order shown.</summary>
    public static IReadOnlyList<string> Phases { get; } = ["gaap", "phase_1", "phase_2", "phase_3"];

    /// <summary>The column a journal phase is shown in.</summary>
    /// <param name="phase">The phase of the journal.</param>
    /// <returns>The column key.</returns>
    public static string Column(string phase)
    {
        ArgumentNullException.ThrowIfNull(phase);
        return Phases.FirstOrDefault(p => phase.StartsWith(p, StringComparison.Ordinal)) ?? Phases[0];
    }

    /// <summary>Tells whether a stored row is a memo, which is in no balance.</summary>
    /// <param name="line">The row.</param>
    /// <returns><see langword="true"/> for goods in transit.</returns>
    public static bool IsMemo(GroupStoredLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return string.Equals(line.IcTag, GroupAccounts.InTransitTag, StringComparison.Ordinal);
    }

    /// <summary>The group account of a stored row.</summary>
    /// <param name="line">The row.</param>
    /// <returns>The account.</returns>
    public static string Account(GroupStoredLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return string.IsNullOrEmpty(line.GroupAccountCode) ? line.AccountCode : line.GroupAccountCode;
    }

    /// <summary>Reads a stored amount.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The amount.</returns>
    public static decimal Parse(string text) => decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ? value : 0m;

    /// <summary>The balances of one entity at 100%, translation difference included.</summary>
    /// <param name="lines">The translated rows.</param>
    /// <param name="cta">The translation difference, as stored with the run (positive for a gain).</param>
    /// <returns>The balances by group account.</returns>
    public static IReadOnlyDictionary<string, decimal> Entity(IReadOnlyList<GroupStoredLine> lines, decimal cta)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var balances = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var line in lines.Where(l => !IsMemo(l)))
        {
            Add(balances, Account(line), Parse(line.TranslatedBalance));
        }

        if (cta != 0m)
        {
            Add(balances, GroupAccounts.Cta, -cta);
        }

        return balances;
    }

    /// <summary>Adds the share of the opening balances of one entity; intercompany rows and investments are left out.</summary>
    /// <param name="opening">The totals to add to.</param>
    /// <param name="lines">The translated opening rows.</param>
    /// <param name="share">The share of the entity.</param>
    public static void AddOpening(IDictionary<string, decimal> opening, IReadOnlyList<GroupStoredLine> lines, decimal share)
    {
        ArgumentNullException.ThrowIfNull(opening);
        ArgumentNullException.ThrowIfNull(lines);
        foreach (var line in lines.Where(l => l.IcTag is null && !string.Equals(l.Nature, "revenue", StringComparison.Ordinal) && !string.Equals(l.Nature, "expense", StringComparison.Ordinal)))
        {
            var account = Account(line);
            if (!string.Equals(account, GroupAccounts.InvestmentSubsidiaries, StringComparison.Ordinal))
            {
                Add(opening, account, GroupMath.Round(Parse(line.TranslatedBalance) * share));
            }
        }
    }

    /// <summary>Adds an amount to an account.</summary>
    /// <param name="balances">The balances.</param>
    /// <param name="account">The account.</param>
    /// <param name="amount">The amount.</param>
    public static void Add(IDictionary<string, decimal> balances, string account, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(balances);
        balances[account] = (balances.TryGetValue(account, out var current) ? current : 0m) + amount;
    }
}
