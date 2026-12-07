// <copyright file="StatementSections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Builds the sections of the income statement and the balance sheet from the postings of their accounts.
/// </summary>
public static class StatementSections
{
    /// <summary>
    /// Builds a section: the accounts of the given types, with their amount on the natural side (credit less debit for revenue,
    /// liabilities and equity, debit less credit otherwise), next to the comparison amount when there is a comparison.
    /// </summary>
    /// <param name="current">The postings of the report.</param>
    /// <param name="comparison">The postings of the comparison, or <see langword="null"/> without one.</param>
    /// <param name="types">The account types of the section.</param>
    /// <param name="creditNormal">Whether the section is on the credit side.</param>
    /// <param name="scale">The currency the amounts are shown in.</param>
    /// <returns>The section.</returns>
    public static StatementSectionDto Build(IReadOnlyList<AccountMovement> current, IReadOnlyList<AccountMovement>? comparison, IReadOnlyCollection<string> types, bool creditNormal, PresentationScale scale)
    {
        ArgumentNullException.ThrowIfNull(current);
        ArgumentNullException.ThrowIfNull(types);
        ArgumentNullException.ThrowIfNull(scale);
        var now = current.Where(m => types.Contains(m.AccountType, StringComparer.Ordinal)).ToList();
        var before = comparison?.Where(m => types.Contains(m.AccountType, StringComparer.Ordinal)).ToList();
        var accounts = now.Concat(before ?? []).GroupBy(m => m.AccountId).Select(g => g.First()).OrderBy(m => m.AccountCode, StringComparer.Ordinal);
        var lines = accounts
            .Select(a => new StatementLineDto(
                a.AccountId,
                a.AccountCode,
                a.AccountName,
                scale.Text(Natural(now, a.AccountId, creditNormal)),
                before is null ? null : scale.Text(Natural(before, a.AccountId, creditNormal))))
            .ToList();
        return new StatementSectionDto(lines, scale.Text(Total(now, creditNormal)), before is null ? null : scale.Text(Total(before, creditNormal)));
    }

    /// <summary>
    /// Sums the amounts on the natural side of the accounts of the given types.
    /// </summary>
    /// <param name="movements">The postings.</param>
    /// <param name="types">The account types.</param>
    /// <param name="creditNormal">Whether the amounts are on the credit side.</param>
    /// <returns>The total in the accounting currency.</returns>
    public static decimal Total(IReadOnlyList<AccountMovement> movements, IReadOnlyCollection<string> types, bool creditNormal)
    {
        ArgumentNullException.ThrowIfNull(movements);
        ArgumentNullException.ThrowIfNull(types);
        return Total([.. movements.Where(m => types.Contains(m.AccountType, StringComparer.Ordinal))], creditNormal);
    }

    private static decimal Total(IReadOnlyList<AccountMovement> movements, bool creditNormal) =>
        creditNormal ? -movements.Sum(m => m.Net) : movements.Sum(m => m.Net);

    private static decimal Natural(IReadOnlyList<AccountMovement> movements, Guid accountId, bool creditNormal)
    {
        var net = movements.Where(m => m.AccountId == accountId).Sum(m => m.Net);
        return creditNormal ? -net : net;
    }
}
