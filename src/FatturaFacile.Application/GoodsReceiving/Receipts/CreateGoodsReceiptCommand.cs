// <copyright file="CreateGoodsReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Creates a goods receipt draft against a purchase order ("POST /api/v1/goods-receipts", Laravel
/// "SaveGoodsReceiptRequest"). Stock moves only when the receipt is posted.
/// </summary>
public sealed record CreateGoodsReceiptCommand : ICommand<GoodsReceiptDto>, ITransactionalRequest
{
    /// <summary>The most lines a receipt may carry.</summary>
    public const int MaxLines = 500;

    /// <summary>The most tracking entries a line may carry.</summary>
    public const int MaxTracking = 5000;

    /// <summary>The largest quantity a request may send.</summary>
    public const decimal MaxQuantity = 999_999_999m;

    /// <summary>Gets the purchase order (required).</summary>
    public Optional<Guid?> PurchaseOrderId { get; init; }

    /// <summary>Gets the receiving warehouse (required).</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the supplier delivery note number (required, at most 80 characters).</summary>
    public Optional<string?> SupplierDdtNumber { get; init; }

    /// <summary>Gets the supplier delivery note date.</summary>
    public Optional<DateOnly?> SupplierDdtDate { get; init; }

    /// <summary>Gets the day the goods arrived (required).</summary>
    public Optional<DateOnly?> PhysicalArrivalDate { get; init; }

    /// <summary>Gets the carrier (at most 160 characters).</summary>
    public Optional<string?> CarrierName { get; init; }

    /// <summary>Gets the carrier tracking number (at most 120 characters).</summary>
    public Optional<string?> TrackingNumber { get; init; }

    /// <summary>Gets the number of packages (required, 0 to 100000).</summary>
    public Optional<int?> PackageCount { get; init; }

    /// <summary>Gets the condition of the packages (required: intact, damaged, partially_damaged, wet or tampered).</summary>
    public Optional<string?> PackageCondition { get; init; }

    /// <summary>Gets the notes on the condition of the packages (required unless intact, at most 2000 characters).</summary>
    public Optional<string?> PackageConditionNotes { get; init; }

    /// <summary>Gets the notes (at most 2000 characters).</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the lines (1 to 500).</summary>
    public Optional<IReadOnlyList<GoodsReceiptLineInput>?> Lines { get; init; }
}
