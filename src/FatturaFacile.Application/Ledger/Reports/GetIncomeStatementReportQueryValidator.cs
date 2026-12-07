// <copyright file="GetIncomeStatementReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Validates <see cref="GetIncomeStatementReportQuery"/> with the rules of the range reports.
/// </summary>
/// <param name="costCenters">The cost center repository.</param>
/// <param name="profitCenters">The profit center repository.</param>
public sealed class GetIncomeStatementReportQueryValidator(IRepository<CostCenter> costCenters, IRepository<ProfitCenter> profitCenters)
    : LedgerRangeReportValidator<GetIncomeStatementReportQuery>(costCenters, profitCenters);
