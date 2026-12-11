// <copyright file="InstallmentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// One installment of a plan as the wizard states it: a preset template or the form of the client.
/// </summary>
/// <param name="TriggerType">The trigger.</param>
/// <param name="CalculationMode">The calculation mode.</param>
/// <param name="Percentage">The percentage of the contract, for a percentage installment.</param>
/// <param name="Amount">The fixed amount, for a fixed installment.</param>
/// <param name="InstrumentType">The instrument.</param>
/// <param name="MilestoneLabel">The label of the milestone, or <see langword="null"/> for "Installment N".</param>
/// <param name="DueDate">The due date.</param>
public sealed record InstallmentInput(
    string? TriggerType,
    string? CalculationMode,
    [property: FixedScaleDecimal(2)] decimal? Percentage,
    [property: FixedScaleDecimal(2)] decimal? Amount,
    string? InstrumentType,
    string? MilestoneLabel = null,
    DateOnly? DueDate = null);
