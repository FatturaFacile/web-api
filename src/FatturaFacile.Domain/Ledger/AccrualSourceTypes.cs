// <copyright file="AccrualSourceTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// Where an accrual or deferral comes from (Laravel "Accrual::SourceTypes").
/// </summary>
public static class AccrualSourceTypes
{
    /// <summary>
    /// An accrual entered by hand.
    /// </summary>
    public const string Manual = "manual";

    /// <summary>
    /// A line of a sales invoice carrying competence dates.
    /// </summary>
    public const string SalesInvoiceLine = "sales_invoice_line";

    /// <summary>
    /// A line of a supplier invoice carrying competence dates.
    /// </summary>
    public const string PassiveInvoiceLine = "passive_invoice_line";

    /// <summary>
    /// A line of a posted journal carrying competence dates.
    /// </summary>
    public const string JournalLine = "journal_line";

    /// <summary>
    /// Gets every source type.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Manual, SalesInvoiceLine, PassiveInvoiceLine, JournalLine];

    /// <summary>
    /// Tells whether a value is a source type.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for one of the four source types.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
