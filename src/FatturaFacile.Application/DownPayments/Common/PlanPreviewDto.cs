// <copyright file="PlanPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The plan the wizard would build for a source, without storing anything.
/// </summary>
/// <param name="Source">The source.</param>
/// <param name="ContractNet">The net of the source.</param>
/// <param name="ContractGross">The gross of the source.</param>
/// <param name="VatBases">The net of the source per VAT rate ("22.00" to "1000.00").</param>
/// <param name="Installments">The installments with their split over the VAT rates.</param>
/// <param name="PlannedGross">The gross the plan asks for, security deposits excluded.</param>
/// <param name="RoundingDrift">The cents the split could not reach.</param>
/// <param name="Presets">The names of the preset templates.</param>
public sealed record PlanPreviewDto(
    PlanSourceDto Source,
    [property: FixedScaleDecimal(2)] decimal ContractNet,
    [property: FixedScaleDecimal(2)] decimal ContractGross,
    IReadOnlyDictionary<string, string> VatBases,
    IReadOnlyList<PlanRow> Installments,
    [property: FixedScaleDecimal(2)] decimal PlannedGross,
    [property: FixedScaleDecimal(2)] decimal RoundingDrift,
    IReadOnlyList<string> Presets);
