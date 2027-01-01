// <copyright file="CrmLeadConversionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>The conversion of leads.</summary>
/// <param name="Total">The leads.</param>
/// <param name="ByStatus">The leads per state.</param>
/// <param name="QualifiedOrConverted">The qualified or converted leads.</param>
/// <param name="Converted">The converted leads.</param>
/// <param name="QualificationRate">The qualified share in percent.</param>
/// <param name="ConversionRate">The converted share in percent.</param>
/// <param name="AverageDaysToConvert">The average days from capture to conversion.</param>
/// <param name="BySource">The sources.</param>
public sealed record CrmLeadConversionDto(
    int Total,
    IReadOnlyDictionary<string, int> ByStatus,
    int QualifiedOrConverted,
    int Converted,
    decimal QualificationRate,
    decimal ConversionRate,
    decimal? AverageDaysToConvert,
    IReadOnlyList<CrmSourceConversionDto> BySource);
