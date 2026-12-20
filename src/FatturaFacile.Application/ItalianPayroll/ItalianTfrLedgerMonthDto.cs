// <copyright file="ItalianTfrLedgerMonthDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>The TFR of a month. The amounts have two decimals; the revaluation amounts are null when no inflation index was given.</summary>
/// <param name="Month">The month (1 to 12).</param>
/// <param name="PeriodId">The payroll period of the month, null when the month was not opened.</param>
/// <param name="Accrual">The TFR accrued in the month.</param>
/// <param name="TransferredToFund">The part paid to the treasury fund or a pension fund.</param>
/// <param name="RetainedInCompany">The part that stays in the company (accrual minus transferred).</param>
/// <param name="CumulativeRetained">The retained part from January to this month.</param>
/// <param name="Revaluation">The revaluation of the retained part up to the end of the year.</param>
/// <param name="SubstituteTax">The 17 percent substitute tax on the revaluation.</param>
/// <param name="NetRevaluation">The revaluation after the substitute tax.</param>
public sealed record ItalianTfrLedgerMonthDto(
    int Month,
    Guid? PeriodId,
    string Accrual,
    string TransferredToFund,
    string RetainedInCompany,
    string CumulativeRetained,
    string? Revaluation,
    string? SubstituteTax,
    string? NetRevaluation);
