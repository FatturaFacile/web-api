// <copyright file="Us1099SummaryTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// The totals of the 1099 summary of a year.
/// </summary>
/// <param name="RecipientsCount">The number of recipients paid during the year.</param>
/// <param name="ReportableRecipientsCount">The number of recipients that have to receive a return.</param>
/// <param name="PaymentsCount">The number of payments.</param>
/// <param name="TotalAmount">The amount of every payment.</param>
/// <param name="ReportableAmount">The amount of the reportable boxes of the reportable recipients.</param>
public sealed record Us1099SummaryTotalsDto(int RecipientsCount, int ReportableRecipientsCount, int PaymentsCount, string TotalAmount, string ReportableAmount);
