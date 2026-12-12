// <copyright file="RmaSettlementLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Settlement;

/// <summary>
/// The settlement of one line of a return.
/// </summary>
/// <param name="LineId">The line.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The refundable quantity (the received one).</param>
/// <param name="FinancialResolution">The financial resolution.</param>
/// <param name="RestockingFeePercent">The restocking fee, in percent.</param>
/// <param name="RestockingFeeAmount">The restocking fee, as an amount.</param>
/// <param name="BaseAmount">The value at the price the customer paid.</param>
/// <param name="NetRefundAmount">The refund net of the fee.</param>
/// <param name="TaxRate">The VAT rate of the refund.</param>
/// <param name="VatAmount">The VAT of the refund.</param>
/// <param name="GrossRefundAmount">The refund with VAT.</param>
/// <param name="Natura">The VAT nature, when the VAT cannot be recovered.</param>
/// <param name="ReplacementProductId">The product shipped as a replacement.</param>
public sealed record RmaSettlementLineDto(
    Guid LineId,
    Guid ProductId,
    string Description,
    decimal Quantity,
    string FinancialResolution,
    decimal RestockingFeePercent,
    decimal RestockingFeeAmount,
    decimal BaseAmount,
    decimal NetRefundAmount,
    decimal TaxRate,
    decimal VatAmount,
    decimal GrossRefundAmount,
    string? Natura,
    Guid ReplacementProductId);
