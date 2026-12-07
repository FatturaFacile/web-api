// <copyright file="GetVatRegisterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Reads a VAT register of a period, as JSON or CSV (Laravel "VatRegisterController@show").
/// </summary>
/// <param name="Type">The register type: "sales" or "purchases".</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Format">The format: "json" (the default) or "csv".</param>
public sealed record GetVatRegisterQuery(string Type, DateOnly? From, DateOnly? To, string? Format) : IQuery<VatRegisterOutcome>
{
    /// <summary>
    /// The format that asks for JSON.
    /// </summary>
    public const string JsonFormat = "json";

    /// <summary>
    /// The format that asks for a CSV file.
    /// </summary>
    public const string CsvFormat = "csv";
}
