// <copyright file="GetPaymentScheduleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Catalog.PaymentTerms;

/// <summary>
/// Computes the due dates of an amount under a payment term, like Laravel "PaymentScheduleRequest".
/// </summary>
/// <param name="Id">The payment term identifier.</param>
public sealed record GetPaymentScheduleQuery(Guid Id) : IQuery<PaymentScheduleDto>
{
    /// <summary>
    /// Gets the amount to split (required, greater than 0).
    /// </summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>
    /// Gets the date the days count from; today when missing.
    /// </summary>
    public Optional<DateTime?> Date { get; init; }
}
