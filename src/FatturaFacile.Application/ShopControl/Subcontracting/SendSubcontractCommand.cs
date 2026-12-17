// <copyright file="SendSubcontractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopControl.Subcontracting;

/// <summary>Sends the components of a subcontracted operation.</summary>
public sealed record SendSubcontractCommand : ICommand<SubcontractOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the production order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the subcontracted operation.</summary>
    public Optional<Guid?> ProductionOrderOperationId { get; init; }

    /// <summary>Gets the subcontractor.</summary>
    public Optional<Guid?> SubcontractorContactId { get; init; }

    /// <summary>Gets the warehouse of the subcontractor.</summary>
    public Optional<Guid?> SubcontractWarehouseId { get; init; }

    /// <summary>Gets the source warehouse, that of the order by default.</summary>
    public Optional<Guid?> SourceWarehouseId { get; init; }

    /// <summary>Gets the quantity to process.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the unit cost, that of the operation by default.</summary>
    public Optional<decimal?> UnitCost { get; init; }

    /// <summary>Gets the posting date, today by default.</summary>
    public Optional<DateOnly?> PostingDate { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the components, those of the operation by default.</summary>
    public Optional<IReadOnlyList<SubcontractComponentInput>?> Components { get; init; }
}
