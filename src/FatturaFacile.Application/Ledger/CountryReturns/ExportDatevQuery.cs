// <copyright file="ExportDatevQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Exports the posted journals of a period as a DATEV booking batch (Laravel "CountryVatReturnController@datev"). Needs accounting
/// access (Laravel policy "viewReturns").
/// </summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="ConsultantNumber">The DATEV consultant number (1 to 9999999), 1001 by default.</param>
/// <param name="ClientNumber">The DATEV client number (1 to 99999), 1 by default.</param>
/// <param name="AccountLength">The length of the account numbers (4 to 8), 4 by default.</param>
public sealed record ExportDatevQuery(DateOnly? From, DateOnly? To, int? ConsultantNumber, int? ClientNumber, int? AccountLength) : IQuery<LedgerExportFile>;
