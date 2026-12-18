// <copyright file="CheckPoBudgetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>Checks whether a purchase order fits the budget of a WBS node and cost category; an order over the tolerance opens a derogation request.</summary>
public sealed record CheckPoBudgetCommand : ICommand<PoBudgetCheckDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the WBS node.</summary>
    public Optional<Guid?> WbsNodeId { get; init; }

    /// <summary>Gets the purchase order.</summary>
    public Optional<Guid?> PurchaseOrderId { get; init; }

    /// <summary>Gets the cost category.</summary>
    public Optional<string?> CostCategory { get; init; }

    /// <summary>Gets the amount of the order.</summary>
    public Optional<decimal?> Amount { get; init; }
}
