// <copyright file="TimeReportWeekDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>The evaluation of one week of the working time report.</summary>
/// <param name="WeekStart">The Monday of the week.</param>
/// <param name="WorkedMinutes">The worked minutes.</param>
/// <param name="LegalMaximumMinutes">The legal weekly maximum, in minutes.</param>
/// <param name="StatutoryOvertimeMinutes">The minutes above the legal maximum.</param>
public sealed record TimeReportWeekDto(string WeekStart, int WorkedMinutes, int LegalMaximumMinutes, int StatutoryOvertimeMinutes);
