// <copyright file="ReverseLogisticsConfigDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// The reverse logistics configuration the screens read: the rules of the company, the reason codes a new return can use, the
/// grading options and the tax rules (Laravel "ReverseLogisticsConfigController").
/// </summary>
/// <param name="Settings">The rules of the company.</param>
/// <param name="ReasonCodes">The active reason codes, with their translated labels.</param>
/// <param name="Grades">The grading options.</param>
/// <param name="TaxRules">The tax rules, translated.</param>
public sealed record ReverseLogisticsConfigDto(
    ReverseLogisticsSettingsDto Settings,
    IReadOnlyList<ReverseLogisticsReasonDto> ReasonCodes,
    IReadOnlyList<ReverseLogisticsGradeDto> Grades,
    ReverseLogisticsTaxRulesDto TaxRules);
