// <copyright file="SiiTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// The books of the Spanish Suministro Inmediato de Informacion (SII): the issued and the received invoices.
/// </summary>
public static class SiiTypes
{
    /// <summary>
    /// The book of the issued invoices (the sales VAT register).
    /// </summary>
    public const string Issued = "issued";

    /// <summary>
    /// The book of the received invoices (the purchases VAT register).
    /// </summary>
    public const string Received = "received";

    /// <summary>
    /// Gets every book.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Issued, Received];

    /// <summary>
    /// Gets the VAT register a book is filled from.
    /// </summary>
    /// <param name="type">The book.</param>
    /// <returns>The sales register for the issued invoices, the purchases register for the received ones.</returns>
    public static string RegisterOf(string type) =>
        string.Equals(type, Issued, StringComparison.Ordinal) ? VatRegisterTypes.Sales : VatRegisterTypes.Purchases;
}
