// <copyright file="CalendarPeriodSpan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// One period a fiscal calendar defines.
/// </summary>
/// <param name="Number">The number of the period, from 1 to 13.</param>
/// <param name="Name">The name of the period.</param>
/// <param name="StartDate">The first day.</param>
/// <param name="EndDate">The last day.</param>
public sealed record CalendarPeriodSpan(int Number, string Name, DateOnly StartDate, DateOnly EndDate);
