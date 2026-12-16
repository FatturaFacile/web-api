// <copyright file="ListPaymentPlansQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.PaymentPlans;

/// <summary>Lists the payment plans, newest first.</summary>
public sealed record ListPaymentPlansQuery : IQuery<IReadOnlyList<PaymentPlanDto>>
{
    /// <summary>Gets the customer, as query-string text.</summary>
    public Optional<string?> CustomerId { get; init; }
}
