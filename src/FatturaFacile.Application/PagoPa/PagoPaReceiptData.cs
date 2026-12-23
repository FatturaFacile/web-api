// <copyright file="PagoPaReceiptData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa;

/// <summary>What a telematic receipt (RT) says, whatever its format.</summary>
/// <param name="Iuv">The unique payment identifier.</param>
/// <param name="Ccp">The payment context code.</param>
/// <param name="NoticeNumber">The number of the payment notice.</param>
/// <param name="PspId">The payment service provider.</param>
/// <param name="PspName">The name of the payment service provider.</param>
/// <param name="PaymentChannel">The channel the debtor paid through.</param>
/// <param name="PaidAmountCents">What was paid, in cents.</param>
/// <param name="FeeCents">The fee of the payment service provider, in cents.</param>
/// <param name="PaymentTimestamp">When the debtor paid, in UTC; <see langword="null"/> when the receipt does not say.</param>
public sealed record PagoPaReceiptData(
    string Iuv,
    string Ccp,
    string? NoticeNumber,
    string? PspId,
    string? PspName,
    string? PaymentChannel,
    long PaidAmountCents,
    long FeeCents,
    DateTime? PaymentTimestamp);
