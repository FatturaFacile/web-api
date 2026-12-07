// <copyright file="GetConsolidatedTrialBalanceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Reads the consolidated trial balance of a run (Laravel "ConsolidationRunController@trialBalance").
/// </summary>
/// <param name="RunId">The run.</param>
public sealed record GetConsolidatedTrialBalanceQuery(Guid RunId) : IQuery<TrialBalanceReportDto>;
