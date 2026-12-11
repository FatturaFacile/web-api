// <copyright file="InstallmentSpec.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// An installment of a payment plan, as the client sent it.
/// </summary>
/// <param name="MilestoneLabel">The label of the milestone (at most 200 characters).</param>
/// <param name="TriggerType">The trigger (required).</param>
/// <param name="DueDate">The due date.</param>
/// <param name="CalculationMode">The calculation mode (required).</param>
/// <param name="Percentage">The percentage of the contract (greater than zero, at most 100).</param>
/// <param name="Amount">The fixed amount (greater than zero, two decimals).</param>
/// <param name="InstrumentType">The instrument (required).</param>
public sealed record InstallmentSpec(
    Optional<string?> MilestoneLabel,
    Optional<string?> TriggerType,
    Optional<DateOnly?> DueDate,
    Optional<string?> CalculationMode,
    Optional<decimal?> Percentage,
    Optional<decimal?> Amount,
    Optional<string?> InstrumentType);
