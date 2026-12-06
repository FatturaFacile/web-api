// <copyright file="CreateBillingPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Creates a billing plan (milestone billing) on a sales order: each item is a share of the net total of the order billed on its
/// own invoice on or after its target date (Laravel "BillingPlanController@store").
/// </summary>
public sealed record CreateBillingPlanCommand : ICommand<BillingPlanDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the sales order (required, of the active tenant).
    /// </summary>
    public Optional<Guid?> SalesOrderId { get; init; }

    /// <summary>
    /// Gets the items (required, one to 100).
    /// </summary>
    public Optional<IReadOnlyList<BillingPlanItemInput>?> Items { get; init; }
}
