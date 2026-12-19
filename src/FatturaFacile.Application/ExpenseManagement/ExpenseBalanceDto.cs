// <copyright file="ExpenseBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>What an employee has open in expense management.</summary>
/// <param name="OpenReports">The reports that are not approved yet.</param>
/// <param name="OpenAmount">The total of those reports.</param>
/// <param name="ApprovedUnpaidAmount">The approved amount that is not paid yet.</param>
/// <param name="AdvancesOutstanding">The travel advances paid and not yet settled.</param>
/// <param name="PerDiemTaxableYtd">The taxable per-diem excess of the year.</param>
/// <param name="Currency">The currency.</param>
public sealed record ExpenseBalanceDto(int OpenReports, decimal OpenAmount, decimal ApprovedUnpaidAmount, decimal AdvancesOutstanding, decimal PerDiemTaxableYtd, string Currency);
