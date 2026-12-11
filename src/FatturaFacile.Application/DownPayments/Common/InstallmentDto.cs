// <copyright file="InstallmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.DownPayments;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// An installment of the payment plan of a chain.
/// </summary>
/// <param name="Id">The installment.</param>
/// <param name="Sequence">The position in the plan.</param>
/// <param name="MilestoneLabel">The label of the milestone.</param>
/// <param name="TriggerType">The trigger.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="CalculationMode">The calculation mode.</param>
/// <param name="Percentage">The percentage of the contract.</param>
/// <param name="AmountNet">The net.</param>
/// <param name="AmountVat">The VAT.</param>
/// <param name="AmountGross">The gross.</param>
/// <param name="InstrumentType">The instrument.</param>
/// <param name="Status">The status.</param>
/// <param name="VatBreakdown">The slices by rate.</param>
/// <param name="LinkedDocumentId">The pro-forma request or receipt it produced.</param>
/// <param name="LinkedInvoiceId">The advance invoice it produced.</param>
public sealed record InstallmentDto(
    Guid Id,
    int Sequence,
    string MilestoneLabel,
    string TriggerType,
    DateOnly? DueDate,
    string CalculationMode,
    [property: FixedScaleDecimal(4)] decimal? Percentage,
    [property: FixedScaleDecimal(2)] decimal AmountNet,
    [property: FixedScaleDecimal(2)] decimal AmountVat,
    [property: FixedScaleDecimal(2)] decimal AmountGross,
    string InstrumentType,
    string Status,
    IReadOnlyList<VatSlice> VatBreakdown,
    Guid? LinkedDocumentId,
    Guid? LinkedInvoiceId)
{
    /// <summary>Presents an installment.</summary>
    /// <param name="row">The installment.</param>
    /// <returns>The installment as shown.</returns>
    public static InstallmentDto From(DownPaymentInstallment row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new InstallmentDto(
            row.Id,
            row.Sequence,
            row.MilestoneLabel,
            row.TriggerType,
            row.DueDate,
            row.CalculationMode,
            row.Percentage,
            row.AmountNet,
            row.AmountVat,
            row.AmountGross,
            row.InstrumentType,
            row.Status,
            DownPaymentJson.ReadSlices(row.VatBreakdownJson),
            row.LinkedDocumentId,
            row.LinkedInvoiceId);
    }
}
