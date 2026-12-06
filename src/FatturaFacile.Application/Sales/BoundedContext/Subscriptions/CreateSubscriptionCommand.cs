// <copyright file="CreateSubscriptionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.Subscriptions;

/// <summary>
/// Activates a recurring subscription ("POST /api/v1/sales-bounded-context/subscriptions").
/// </summary>
public sealed record CreateSubscriptionCommand : ICommand<SbcRecurringSubscriptionDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Optional<Guid?> DossierId { get; init; }

    /// <summary>
    /// Gets the contract code.
    /// </summary>
    public Optional<string?> ContractCode { get; init; }

    /// <summary>
    /// Gets the plan name.
    /// </summary>
    public Optional<string?> PlanName { get; init; }

    /// <summary>
    /// Gets the billing cycle.
    /// </summary>
    public Optional<string?> BillingCycle { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the base recurring amount.
    /// </summary>
    public Optional<decimal?> BaseRecurringAmount { get; init; }

    /// <summary>
    /// Gets the pro rata active days.
    /// </summary>
    public Optional<int?> ProRataActiveDays { get; init; }

    /// <summary>
    /// Gets the pro rata period days.
    /// </summary>
    public Optional<int?> ProRataPeriodDays { get; init; }

    /// <summary>
    /// Gets the indexation type.
    /// </summary>
    public Optional<string?> IndexationType { get; init; }

    /// <summary>
    /// Gets the action.
    /// </summary>
    public Optional<string?> Action { get; init; }

    /// <summary>
    /// Gets the new amount.
    /// </summary>
    public Optional<decimal?> NewAmount { get; init; }

    /// <summary>
    /// Gets the index rate percentage.
    /// </summary>
    public Optional<decimal?> IndexRatePct { get; init; }

    /// <summary>
    /// Gets the churn reason.
    /// </summary>
    public Optional<string?> ChurnReason { get; init; }
}
