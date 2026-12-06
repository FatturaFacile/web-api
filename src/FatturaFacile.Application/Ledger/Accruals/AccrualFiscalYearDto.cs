// <copyright file="AccrualFiscalYearDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// The fiscal year the accruals schedule was built for.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="YearCode">The code of the year.</param>
/// <param name="StartDate">The first day.</param>
/// <param name="EndDate">The last day.</param>
/// <param name="Status">The status.</param>
public sealed record AccrualFiscalYearDto(Guid Id, string YearCode, string StartDate, string EndDate, string Status);
