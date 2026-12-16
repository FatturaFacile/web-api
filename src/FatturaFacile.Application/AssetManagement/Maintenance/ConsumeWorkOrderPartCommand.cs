// <copyright file="ConsumeWorkOrderPartCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Issues a spare part from the inventory to a work order.</summary>
public sealed record ConsumeWorkOrderPartCommand : ICommand<WorkOrderPartDto>, ITransactionalRequest
{
    /// <summary>Gets the work order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the product.</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the warehouse; the oldest active one when not given.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }
}
