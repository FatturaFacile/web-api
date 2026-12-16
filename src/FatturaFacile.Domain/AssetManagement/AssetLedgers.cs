// <copyright file="AssetLedgers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>
/// The parallel books an asset is kept in (Laravel "AssetLedger"). The statutory (civil) book is the one of the asset master record and the
/// only one posted to the general ledger by default; the tax (fiscal) book tracks the depreciation deducted for tax purposes and is
/// reconciled in the tax return, not posted. "civil" and "fiscal" are accepted as aliases.
/// </summary>
public static class AssetLedgers
{
    /// <summary>The statutory (civil) book.</summary>
    public const string Statutory = "statutory";

    /// <summary>The tax (fiscal) book.</summary>
    public const string Tax = "tax";

    /// <summary>The IFRS book.</summary>
    public const string Ifrs = "ifrs";

    /// <summary>The management book.</summary>
    public const string Management = "management";

    /// <summary>Gets the canonical ledger types.</summary>
    public static IReadOnlyList<string> All { get; } = [Statutory, Tax, Ifrs, Management];

    /// <summary>Gets the canonical ledger types plus the civil and fiscal aliases.</summary>
    public static IReadOnlyList<string> Accepted { get; } = [Statutory, Tax, Ifrs, Management, "civil", "fiscal"];

    /// <summary>Maps the civil and fiscal aliases to the canonical ledger type.</summary>
    /// <param name="ledgerType">The ledger type sent, or <see langword="null"/>.</param>
    /// <returns>The canonical ledger type.</returns>
    public static string Normalize(string? ledgerType) => ledgerType switch
    {
        null or "" or "civil" => Statutory,
        "fiscal" => Tax,
        _ => ledgerType,
    };
}
