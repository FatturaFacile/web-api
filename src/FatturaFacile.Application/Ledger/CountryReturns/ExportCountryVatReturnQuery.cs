// <copyright file="ExportCountryVatReturnQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Exports a national VAT return as a CSV file (Laravel "CountryVatReturnController@ustvaExport", "@modelo303Export" and
/// "@ca3Export"). Needs accounting access.
/// </summary>
/// <param name="Form">The form: "ustva", "modelo-303" or "ca3".</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Credit">The credit that is set against the VAT due.</param>
public sealed record ExportCountryVatReturnQuery(string Form, DateOnly? From, DateOnly? To, decimal? Credit) : IQuery<LedgerExportFile>, ICountryVatReturnRequest;
