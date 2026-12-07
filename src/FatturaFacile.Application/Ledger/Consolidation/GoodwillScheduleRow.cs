// <copyright file="GoodwillScheduleRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// One fiscal year of the goodwill of an acquisition, in the group currency.
/// </summary>
/// <param name="Year">The fiscal year.</param>
/// <param name="Opening">The goodwill at the beginning of the year.</param>
/// <param name="Amortisation">The amortisation of the year.</param>
/// <param name="Impairment">The impairment of the year.</param>
/// <param name="Closing">The goodwill at the end of the year.</param>
public sealed record GoodwillScheduleRow(int Year, decimal Opening, decimal Amortisation, decimal Impairment, decimal Closing);
