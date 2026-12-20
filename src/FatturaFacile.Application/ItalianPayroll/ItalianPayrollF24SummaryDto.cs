// <copyright file="ItalianPayrollF24SummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>The taxes and contributions of a month of payroll to pay with the F24 form.</summary>
/// <param name="PeriodId">The period.</param>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
/// <param name="DueDate">The due date (the 16th of the following month), as yyyy-MM-dd.</param>
/// <param name="Lines">The lines to pay (the lines of zero are left out).</param>
/// <param name="Total">The total to pay, with two decimals.</param>
public sealed record ItalianPayrollF24SummaryDto(Guid PeriodId, int Year, int Month, string DueDate, IReadOnlyList<ItalianPayrollF24LineDto> Lines, string Total);
