// <copyright file="GetTrialBalanceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Reads the trial balance of an accounting period.
/// </summary>
/// <param name="PeriodId">The period.</param>
public sealed record GetTrialBalanceQuery(Guid PeriodId) : IQuery<TrialBalanceReportDto>;
