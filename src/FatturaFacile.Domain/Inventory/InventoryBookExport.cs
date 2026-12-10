// <copyright file="InventoryBookExport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// An immutable, checksummed snapshot of the year-end inventory book (table "inventory_book_exports", the "libro inventari") that is
/// kept for audit retrieval. The payload is the JSON of the book, the checksum its SHA-256.
/// </summary>
public sealed class InventoryBookExport : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a generated export.
    /// </summary>
    public const string Generated = "generated";

    /// <summary>
    /// Initializes a new instance of the <see cref="InventoryBookExport"/> class.
    /// </summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="asOf">The valuation date.</param>
    /// <param name="warehouseId">The warehouse the book is limited to, if any.</param>
    /// <param name="figures">The totals of the book.</param>
    /// <param name="seal">The payload with its checksum and its author.</param>
    public InventoryBookExport(int year, DateOnly asOf, Guid? warehouseId, InventoryBookFigures figures, InventoryBookSeal seal)
    {
        ArgumentNullException.ThrowIfNull(figures);
        ArgumentNullException.ThrowIfNull(seal);
        Year = year;
        AsOf = asOf;
        WarehouseId = warehouseId;
        RowsCount = figures.RowsCount;
        TotalQuantity = figures.TotalQuantity;
        TotalValue = figures.TotalValue;
        GlInventoryBalance = figures.GlInventoryBalance;
        Difference = figures.Difference;
        MethodBreakdown = figures.MethodBreakdown;
        Payload = seal.Payload;
        Checksum = seal.Checksum;
        GeneratedBy = seal.GeneratedBy;
        GeneratedAt = seal.GeneratedAt;
    }

    private InventoryBookExport()
    {
        MethodBreakdown = string.Empty;
        Payload = string.Empty;
        Checksum = string.Empty;
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company of the export (the tenant, as in the legacy backend).
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the fiscal year.
    /// </summary>
    public int Year { get; }

    /// <summary>
    /// Gets the valuation date.
    /// </summary>
    public DateOnly AsOf { get; }

    /// <summary>
    /// Gets the warehouse the book is limited to, if any.
    /// </summary>
    public Guid? WarehouseId { get; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; } = Generated;

    /// <summary>
    /// Gets the number of rows of the book.
    /// </summary>
    public int RowsCount { get; }

    /// <summary>
    /// Gets the total quantity.
    /// </summary>
    public decimal TotalQuantity { get; }

    /// <summary>
    /// Gets the total value.
    /// </summary>
    public decimal TotalValue { get; }

    /// <summary>
    /// Gets the balance of the inventory ledger accounts at the valuation date.
    /// </summary>
    public decimal GlInventoryBalance { get; }

    /// <summary>
    /// Gets the difference between the book value and the ledger balance.
    /// </summary>
    public decimal Difference { get; }

    /// <summary>
    /// Gets the JSON of the totals per valuation method.
    /// </summary>
    public string MethodBreakdown { get; }

    /// <summary>
    /// Gets the JSON of the whole book.
    /// </summary>
    public string Payload { get; }

    /// <summary>
    /// Gets the SHA-256 of the payload (lower-case hexadecimal).
    /// </summary>
    public string Checksum { get; }

    /// <summary>
    /// Gets the user that generated the export.
    /// </summary>
    public Guid? GeneratedBy { get; }

    /// <summary>
    /// Gets when the export was generated.
    /// </summary>
    public DateTime GeneratedAt { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Assigns the company of the export.
    /// </summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
