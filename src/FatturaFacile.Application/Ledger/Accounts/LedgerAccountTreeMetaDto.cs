// <copyright file="LedgerAccountTreeMetaDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// The totals and the backend-seeded UI copy that come with the chart of accounts tree.
/// </summary>
/// <param name="TotalAccounts">The number of accounts in the filtered chart.</param>
/// <param name="PostableAccounts">The number of postable accounts.</param>
/// <param name="ActiveAccounts">The number of active accounts.</param>
/// <param name="MaxDepth">The depth of the deepest node.</param>
/// <param name="Standards">The templates the accounts come from.</param>
/// <param name="UiCopy">The localized labels of the chart screens.</param>
public sealed record LedgerAccountTreeMetaDto(
    int TotalAccounts,
    int PostableAccounts,
    int ActiveAccounts,
    int MaxDepth,
    IReadOnlyList<string> Standards,
    IReadOnlyDictionary<string, string> UiCopy)
{
    /// <summary>
    /// Builds the metadata of the response envelope.
    /// </summary>
    /// <returns>The metadata, with snake case keys.</returns>
    public IReadOnlyDictionary<string, object?> ToMeta() => new Dictionary<string, object?>(StringComparer.Ordinal)
    {
        ["total_accounts"] = TotalAccounts,
        ["postable_accounts"] = PostableAccounts,
        ["active_accounts"] = ActiveAccounts,
        ["max_depth"] = MaxDepth,
        ["standards"] = Standards,
        ["ui_copy"] = UiCopy,
    };
}
