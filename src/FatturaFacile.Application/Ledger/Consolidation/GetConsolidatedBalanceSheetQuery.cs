// <copyright file="GetConsolidatedBalanceSheetQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Reads the consolidated balance sheet of a run (Laravel "ConsolidationRunController@balanceSheet").
/// </summary>
/// <param name="RunId">The run.</param>
public sealed record GetConsolidatedBalanceSheetQuery(Guid RunId) : IQuery<BalanceSheetReportDto>;
