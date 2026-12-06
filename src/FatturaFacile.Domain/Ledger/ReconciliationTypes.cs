// <copyright file="ReconciliationTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The kinds of account reconciliation run (Laravel rule "in:subledger_ar,subledger_ap,gr_ir,inventory,project") and their statuses.
/// </summary>
public static class ReconciliationTypes
{
    /// <summary>
    /// The customer control account against the open customer items.
    /// </summary>
    public const string SubledgerAr = "subledger_ar";

    /// <summary>
    /// The supplier control account against the open supplier items.
    /// </summary>
    public const string SubledgerAp = "subledger_ap";

    /// <summary>
    /// The goods received / invoice received clearing account.
    /// </summary>
    public const string GrIr = "gr_ir";

    /// <summary>
    /// The inventory control account.
    /// </summary>
    public const string Inventory = "inventory";

    /// <summary>
    /// The project control account.
    /// </summary>
    public const string Project = "project";

    /// <summary>
    /// The status of a run whose variance is nil.
    /// </summary>
    public const string Balanced = "balanced";

    /// <summary>
    /// The status of a run with a variance.
    /// </summary>
    public const string Discrepancy = "discrepancy";

    /// <summary>
    /// The matching of an item that the reconciliation did by itself.
    /// </summary>
    public const string Automatic = "automatic";

    /// <summary>
    /// The maximum length of the type, status and match type columns.
    /// </summary>
    public const int MaxLength = 30;

    /// <summary>
    /// Gets every reconciliation type.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [SubledgerAr, SubledgerAp, GrIr, Inventory, Project];

    /// <summary>
    /// Tells whether a value is a reconciliation type.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for one of the five types.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
