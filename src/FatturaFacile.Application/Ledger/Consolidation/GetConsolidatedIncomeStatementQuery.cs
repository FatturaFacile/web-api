// <copyright file="GetConsolidatedIncomeStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Reads the consolidated income statement of a run (Laravel "ConsolidationRunController@incomeStatement").
/// </summary>
/// <param name="RunId">The run.</param>
public sealed record GetConsolidatedIncomeStatementQuery(Guid RunId) : IQuery<IncomeStatementReportDto>;
