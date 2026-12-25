// <copyright file="CashPeriods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Scadenzario;
using Parameters = FatturaFacile.Application.WithholdingRecipients.WithholdingRecipientParameters;

namespace FatturaFacile.Application.WithholdingRecipients.Calculation;

/// <summary>
/// Cash principle: the tax accrues in the month of the payment. With the extended cash rule a payment made by 12 January for a service of
/// the year before belongs to that year. The F24 is due on the 16th of the following month, moved to the next working day.
/// </summary>
public static class CashPeriods
{
    /// <summary>Gets the tax year of a payment.</summary>
    /// <param name="paymentDate">The payment date.</param>
    /// <param name="serviceDate">The service date.</param>
    /// <returns>The year.</returns>
    public static int TaxYear(DateOnly paymentDate, DateOnly serviceDate) =>
        paymentDate is { Month: 1, Day: <= 12 } && serviceDate.Year == paymentDate.Year - 1 ? paymentDate.Year - 1 : paymentDate.Year;

    /// <summary>Gets the F24 due date of a payment.</summary>
    /// <param name="paymentDate">The payment date.</param>
    /// <returns>The due date.</returns>
    public static DateOnly F24DueDate(DateOnly paymentDate) =>
        F24DeadlineCalendar.NextWorkingDay(new DateOnly(paymentDate.Year, paymentDate.Month, Parameters.F24DueDay).AddMonths(1));
}
