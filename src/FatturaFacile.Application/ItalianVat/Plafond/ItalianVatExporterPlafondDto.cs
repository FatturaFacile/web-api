// <copyright file="ItalianVatExporterPlafondDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// The assessment of the plafond of the company as a habitual exporter (Laravel "HabitualExporterPlafondResource").
/// </summary>
/// <param name="Mode">The reference mode.</param>
/// <param name="AsOf">The date of the check.</param>
/// <param name="ReferencePeriod">The period whose export turnover makes the plafond.</param>
/// <param name="UsagePeriod">The period whose purchases without VAT use it.</param>
/// <param name="ExportTurnover">The export turnover.</param>
/// <param name="Plafond">The plafond (never negative).</param>
/// <param name="Used">The purchases without VAT.</param>
/// <param name="Residual">What is left (never negative).</param>
/// <param name="UsagePercentage">The used share.</param>
/// <param name="Status">"ok", "warning", "exhausted" or "exceeded".</param>
/// <param name="Exceeded">Whether the purchases exceed the plafond.</param>
/// <param name="Excess">The excess.</param>
/// <param name="RegularizationDeadline">The last day to regularize the excess.</param>
/// <param name="PeriodKey">The key of the period, used to raise the alert once.</param>
public sealed record ItalianVatExporterPlafondDto(
    string Mode,
    DateOnly AsOf,
    ItalianVatDateRange ReferencePeriod,
    ItalianVatDateRange UsagePeriod,
    [property: FixedScaleDecimal(2)] decimal ExportTurnover,
    [property: FixedScaleDecimal(2)] decimal Plafond,
    [property: FixedScaleDecimal(2)] decimal Used,
    [property: FixedScaleDecimal(2)] decimal Residual,
    [property: FixedScaleDecimal(2)] decimal UsagePercentage,
    string Status,
    bool Exceeded,
    [property: FixedScaleDecimal(2)] decimal Excess,
    DateOnly? RegularizationDeadline,
    string PeriodKey);
