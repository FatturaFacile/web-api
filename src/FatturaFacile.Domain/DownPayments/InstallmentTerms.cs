// <copyright file="InstallmentTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// The terms of one installment of a payment plan, as the plan wizard computed them.
/// </summary>
public sealed record InstallmentTerms
{
    /// <summary>Gets the label of the milestone.</summary>
    public string MilestoneLabel { get; init; } = string.Empty;

    /// <summary>Gets the trigger, see <see cref="InstallmentTriggers"/>.</summary>
    public string TriggerType { get; init; } = InstallmentTriggers.CustomDate;

    /// <summary>Gets the due date.</summary>
    public DateOnly? DueDate { get; init; }

    /// <summary>Gets the calculation mode, see <see cref="CalculationModes"/>.</summary>
    public string CalculationMode { get; init; } = CalculationModes.Percentage;

    /// <summary>Gets the percentage of the contract, for a percentage installment.</summary>
    public decimal? Percentage { get; init; }

    /// <summary>Gets the net amount.</summary>
    public decimal AmountNet { get; init; }

    /// <summary>Gets the VAT amount.</summary>
    public decimal AmountVat { get; init; }

    /// <summary>Gets the gross amount.</summary>
    public decimal AmountGross { get; init; }

    /// <summary>Gets the instrument, see <see cref="InstrumentTypes"/>.</summary>
    public string InstrumentType { get; init; } = InstrumentTypes.AdvanceInvoiceImmediate;

    /// <summary>Gets the split over the VAT rates, as JSON.</summary>
    public string? VatBreakdownJson { get; init; }
}
