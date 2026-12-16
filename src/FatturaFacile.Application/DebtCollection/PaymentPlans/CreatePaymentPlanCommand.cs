// <copyright file="CreatePaymentPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.PaymentPlans;

/// <summary>Records a payment plan; dunning of the customer is suspended while the plan is active.</summary>
public sealed record CreatePaymentPlanCommand : ICommand<PaymentPlanDto>, ITransactionalRequest
{
    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the total the plan repays.</summary>
    public Optional<decimal?> TotalAmount { get; init; }

    /// <summary>Gets the first day of the plan.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the last day of the plan.</summary>
    public Optional<DateOnly?> EndDate { get; init; }

    /// <summary>Gets the open items the plan covers; every item of the customer when omitted.</summary>
    public Optional<IReadOnlyList<string>?> ReceivableItemIds { get; init; }

    /// <summary>Gets the installments, at most 120.</summary>
    public Optional<IReadOnlyList<PlanInstallmentFields>?> Installments { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
