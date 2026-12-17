// <copyright file="CreateProductionOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Plans a production order.</summary>
public sealed record CreateProductionOrderCommand : ICommand<ProductionOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the item to produce.</summary>
    public Optional<Guid?> MfgItemId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> TargetQuantity { get; init; }

    /// <summary>Gets the planned start.</summary>
    public Optional<DateOnly?> PlannedStartDate { get; init; }

    /// <summary>Gets the planned end.</summary>
    public Optional<DateOnly?> PlannedEndDate { get; init; }

    /// <summary>Gets the bill of materials.</summary>
    public Optional<Guid?> BomId { get; init; }

    /// <summary>Gets the routing.</summary>
    public Optional<Guid?> RoutingId { get; init; }

    /// <summary>Gets the project, not supported yet.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the sales order.</summary>
    public Optional<Guid?> SalesOrderId { get; init; }

    /// <summary>Gets the component warehouse.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the output warehouse.</summary>
    public Optional<Guid?> ReceiptWarehouseId { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
