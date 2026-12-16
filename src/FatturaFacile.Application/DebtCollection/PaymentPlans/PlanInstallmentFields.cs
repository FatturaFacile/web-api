// <copyright file="PlanInstallmentFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.PaymentPlans;

/// <summary>The fields of one installment of a payment plan, as sent by the client.</summary>
public sealed record PlanInstallmentFields
{
    /// <summary>Gets the day the installment falls due.</summary>
    public Optional<DateOnly?> DueDate { get; init; }

    /// <summary>Gets the amount.</summary>
    public Optional<decimal?> Amount { get; init; }
}
