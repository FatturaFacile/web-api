// <copyright file="PreviewInventoryLandedCostQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Computes the allocation of a landed cost without storing anything.
/// </summary>
public sealed record PreviewInventoryLandedCostQuery : IQuery<LandedCostPreviewDto>, IInventoryLandedCostBody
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
