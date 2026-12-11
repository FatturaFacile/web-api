// <copyright file="PlanRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// One installment of a computed plan.
/// </summary>
/// <param name="Sequence">The position in the plan, from 1.</param>
/// <param name="MilestoneLabel">The label of the milestone.</param>
/// <param name="TriggerType">The trigger.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="CalculationMode">The calculation mode.</param>
/// <param name="Percentage">The percentage of the contract, for a percentage installment.</param>
/// <param name="AmountNet">The net.</param>
/// <param name="AmountVat">The VAT.</param>
/// <param name="AmountGross">The gross.</param>
/// <param name="InstrumentType">The instrument.</param>
/// <param name="VatBreakdown">The slices by rate.</param>
/// <param name="RoundingDrift">What the slices miss of a requested gross.</param>
public sealed record PlanRow(
    int Sequence,
    string MilestoneLabel,
    string TriggerType,
    DateOnly? DueDate,
    string CalculationMode,
    [property: FixedScaleDecimal(2)] decimal? Percentage,
    [property: FixedScaleDecimal(2)] decimal AmountNet,
    [property: FixedScaleDecimal(2)] decimal AmountVat,
    [property: FixedScaleDecimal(2)] decimal AmountGross,
    string InstrumentType,
    IReadOnlyList<VatSlice> VatBreakdown,
    [property: FixedScaleDecimal(2)] decimal RoundingDrift);
