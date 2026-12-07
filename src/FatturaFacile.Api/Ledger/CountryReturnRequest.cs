// <copyright file="CountryReturnRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// Reads the query strings of the national VAT returns and exports of the general ledger.
/// </summary>
public static class CountryReturnRequest
{
    /// <summary>
    /// Reads the period and the credit of a periodic return ("from", "to", "credit").
    /// </summary>
    /// <param name="form">The form.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetCountryVatReturnQuery ReadReturn(string form, IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetCountryVatReturnQuery(form, reader.ReadDate("from"), reader.ReadDate("to"), reader.ReadDecimal("credit"));
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the period and the credit of the CSV export of a periodic return ("from", "to", "credit").
    /// </summary>
    /// <param name="form">The form.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ExportCountryVatReturnQuery ReadExport(string form, IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new ExportCountryVatReturnQuery(form, reader.ReadDate("from"), reader.ReadDate("to"), reader.ReadDecimal("credit"));
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the year of the annual Spanish summary ("year").
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetModelo390Query ReadModelo390(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetModelo390Query(reader.ReadInt("year"));
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the query string of the DATEV export ("from", "to", "consultant_number", "client_number", "account_length").
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ExportDatevQuery ReadDatev(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new ExportDatevQuery(
            reader.ReadDate("from"),
            reader.ReadDate("to"),
            reader.ReadInt("consultant_number"),
            reader.ReadInt("client_number"),
            reader.ReadInt("account_length"));
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the query string of the SII export ("from", "to").
    /// </summary>
    /// <param name="type">The book from the route.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ExportSiiQuery ReadSii(string type, IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new ExportSiiQuery(type, reader.ReadDate("from"), reader.ReadDate("to"));
        reader.ThrowIfInvalid();
        return result;
    }
}
