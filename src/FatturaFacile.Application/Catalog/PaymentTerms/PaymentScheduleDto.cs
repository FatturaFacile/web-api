// <copyright file="PaymentScheduleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.Application.Catalog.PaymentTerms;

/// <summary>
/// The due dates of an amount under a payment term ("GET /api/v1/catalog/payment-terms/{id}/schedule").
/// </summary>
/// <param name="PaymentTermId">The payment term.</param>
/// <param name="Code">The code of the payment term.</param>
/// <param name="BaseDate">The date the days count from.</param>
/// <param name="Total">The amount that was split.</param>
/// <param name="Installments">The due dates, in order.</param>
/// <param name="Discount">The early-payment discount, or <see langword="null"/> when the term has none.</param>
public sealed record PaymentScheduleDto(
    Guid PaymentTermId,
    string Code,
    DateOnly BaseDate,
    decimal Total,
    IReadOnlyList<PaymentScheduleEntry> Installments,
    EarlyPaymentDiscount? Discount);
