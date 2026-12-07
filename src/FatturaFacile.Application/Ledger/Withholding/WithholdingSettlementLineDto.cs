// <copyright file="WithholdingSettlementLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// A line of a withholding settlement as the API returns it (Laravel "WithholdingSettlementResource" line): amounts are
/// fixed-decimal texts.
/// </summary>
/// <param name="PassiveInvoiceId">The supplier invoice.</param>
/// <param name="SupplierPaymentId">The payment.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="PaidAt">The day of the payment.</param>
/// <param name="WithholdingType">The type of the withholding.</param>
/// <param name="Reason">The reason code.</param>
/// <param name="F24Code">The F24 tax code.</param>
/// <param name="GrossPaid">The gross amount the payment stands for.</param>
/// <param name="TaxableAmount">The taxable amount.</param>
/// <param name="RatePercent">The withholding rate in percent.</param>
/// <param name="WithheldAmount">The tax withheld.</param>
/// <param name="DetailAssumed">Whether the taxable amount was assumed.</param>
public sealed record WithholdingSettlementLineDto(
    Guid PassiveInvoiceId,
    Guid SupplierPaymentId,
    Guid SupplierId,
    string InvoiceNumber,
    string PaidAt,
    string WithholdingType,
    string? Reason,
    string? F24Code,
    string GrossPaid,
    string TaxableAmount,
    string? RatePercent,
    string WithheldAmount,
    bool DetailAssumed)
{
    /// <summary>
    /// Builds the DTO of a line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The DTO.</returns>
    public static WithholdingSettlementLineDto From(WithholdingSettlementLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new WithholdingSettlementLineDto(
            line.PassiveInvoiceId,
            line.SupplierPaymentId,
            line.SupplierId,
            line.InvoiceNumber,
            LedgerDateFormat.Day(line.PaidAt),
            line.WithholdingType,
            line.Reason,
            line.F24Code,
            VatSettlementDto.Two(line.GrossPaid),
            VatSettlementDto.Two(line.TaxableAmount),
            line.RatePercent is { } rate ? VatSettlementDto.Two(rate) : null,
            VatSettlementDto.Two(line.WithheldAmount),
            line.DetailAssumed);
    }
}
