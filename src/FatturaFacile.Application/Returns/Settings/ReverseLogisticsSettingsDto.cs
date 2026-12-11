// <copyright file="ReverseLogisticsSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// The return rules of the company.
/// </summary>
/// <param name="ReturnWindowDays">The return window, in days.</param>
/// <param name="WarrantyWindowDays">The warranty window, in days.</param>
/// <param name="DefaultRestockingFeePercent">The default restocking fee, in percent.</param>
/// <param name="AdvanceReplacementSlaDays">The advance replacement SLA, in days.</param>
/// <param name="OutletDevaluationGradeBPercent">The devaluation of grade B goods, in percent.</param>
/// <param name="OutletDevaluationGradeCPercent">The devaluation of grade C goods, in percent.</param>
public sealed record ReverseLogisticsSettingsDto(
    int ReturnWindowDays,
    int WarrantyWindowDays,
    decimal DefaultRestockingFeePercent,
    int AdvanceReplacementSlaDays,
    decimal OutletDevaluationGradeBPercent,
    decimal OutletDevaluationGradeCPercent);
