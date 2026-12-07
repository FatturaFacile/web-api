// <copyright file="IGeneralLedgerFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// The filters of the general ledger listing (Laravel "GeneralLedgerRequest").
/// </summary>
public interface IGeneralLedgerFilter
{
    /// <summary>
    /// Gets the first posting day.
    /// </summary>
    public DateOnly? FromDate { get; }

    /// <summary>
    /// Gets the last posting day.
    /// </summary>
    public DateOnly? ToDate { get; }

    /// <summary>
    /// Gets the code of the account the listing is restricted to.
    /// </summary>
    public string? AccountCode { get; }

    /// <summary>
    /// Gets the source filter: "all" (default), "invoices", "payments" or "banking".
    /// </summary>
    public string? Source { get; }

    /// <summary>
    /// Gets the date format: "iso" (default) or "european".
    /// </summary>
    public string? DateFormat { get; }
}
