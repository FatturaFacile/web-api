// <copyright file="PaymentSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// The due dates and the early-payment discount of an amount under a payment term.
/// </summary>
/// <param name="Total">The amount the schedule splits.</param>
/// <param name="Installments">The due dates, in order.</param>
/// <param name="Discount">The early-payment discount, or <see langword="null"/> when the term has none.</param>
public sealed record PaymentSchedule(decimal Total, IReadOnlyList<PaymentScheduleEntry> Installments, EarlyPaymentDiscount? Discount);
