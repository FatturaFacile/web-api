// <copyright file="CreateInventoryLandedCostCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Creates a draft landed cost document after checking that its cost can be allocated.
/// </summary>
public sealed record CreateInventoryLandedCostCommand : ICommand<InventoryLandedCostDocumentDto>, ITransactionalRequest, IInventoryLandedCostBody
{
    /// <inheritdoc />
    public Optional<DateOnly?> DocumentDate { get; init; }

    /// <inheritdoc />
    public Optional<string?> CostType { get; init; }

    /// <inheritdoc />
    public Optional<string?> AllocationKey { get; init; }

    /// <inheritdoc />
    public Optional<string?> Currency { get; init; }

    /// <inheritdoc />
    public Optional<decimal?> ExchangeRate { get; init; }

    /// <inheritdoc />
    public Optional<decimal?> TotalAmount { get; init; }

    /// <inheritdoc />
    public Optional<Guid?> SupplierInvoiceId { get; init; }

    /// <inheritdoc />
    public Optional<string?> Notes { get; init; }

    /// <inheritdoc />
    public Optional<IReadOnlyList<string>?> ReceiptIds { get; init; }

    /// <inheritdoc />
    public Optional<IReadOnlyList<string>?> PurchaseOrderIds { get; init; }
}
