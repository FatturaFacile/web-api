// <copyright file="AccrualFiscalWindow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// The fiscal window an accruals schedule is built for: a fiscal year, or a calendar year when the tenant has no such fiscal year.
/// </summary>
/// <param name="FiscalYear">The fiscal year, when one was found.</param>
/// <param name="YearLabel">The label of the year.</param>
/// <param name="Start">The first day of the window.</param>
/// <param name="End">The last day of the window, the cut-off.</param>
public sealed record AccrualFiscalWindow(FiscalYear? FiscalYear, string YearLabel, DateOnly Start, DateOnly End);
