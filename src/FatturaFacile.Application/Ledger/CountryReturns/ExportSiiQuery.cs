// <copyright file="ExportSiiQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Exports a SII book of a period as an XML file (Laravel "LocalizationPackController@sii"). Needs accounting access (Laravel policy
/// "viewRegisters"); an unknown book is a 404.
/// </summary>
/// <param name="Type">The book: "issued" or "received".</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record ExportSiiQuery(string Type, DateOnly? From, DateOnly? To) : IQuery<LedgerExportFile>;
