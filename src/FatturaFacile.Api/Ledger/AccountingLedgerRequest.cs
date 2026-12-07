// <copyright file="AccountingLedgerRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.GeneralLedgerBook;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// Reads the query strings of the accounting endpoints of the mobile API (general ledger and vendor aging).
/// </summary>
public static class AccountingLedgerRequest
{
    /// <summary>
    /// Reads the filters and the page of the general ledger ("from_date", "to_date", "account_code", "source", "date_format", "page",
    /// "per_page").
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetGeneralLedgerQuery ReadPage(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetGeneralLedgerQuery(
            reader.ReadDate("from_date"),
            reader.ReadDate("to_date"),
            reader.ReadString("account_code"),
            reader.ReadString("source"),
            reader.ReadString("date_format"),
            reader.ReadInt("page"),
            reader.ReadInt("per_page"));
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the filters of the general ledger export ("from_date", "to_date", "account_code", "source", "date_format", "format").
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ExportGeneralLedgerQuery ReadExport(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new ExportGeneralLedgerQuery(
            reader.ReadDate("from_date"),
            reader.ReadDate("to_date"),
            reader.ReadString("account_code"),
            reader.ReadString("source"),
            reader.ReadString("date_format"),
            reader.ReadString("format"));
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the filters of the vendor aging ("as_of_date", "supplier_id").
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetVendorAgingQuery ReadVendorAging(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetVendorAgingQuery(reader.ReadDate("as_of_date"), reader.ReadGuid("supplier_id"));
        reader.ThrowIfInvalid();
        return result;
    }
}
