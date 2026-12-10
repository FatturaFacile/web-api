// <copyright file="StockLot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A lot (batch) of a stock item (table "stock_lots"). This is the part of the legacy table the inventory slices need so far
/// (identity, dates, quarantine and compliance status); the lot slice extends it.
/// </summary>
/// <param name="stockItemId">The stock item.</param>
/// <param name="lotNumber">The lot number (at most 100 characters, unique per item and tenant).</param>
public sealed class StockLot(Guid stockItemId, string lotNumber) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of a lot number.
    /// </summary>
    public const int LotNumberMaxLength = 100;

    /// <summary>
    /// The compliance status of a lot that may be used.
    /// </summary>
    public const string ComplianceReleased = "released";

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the stock item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the lot number.
    /// </summary>
    public string LotNumber { get; } = lotNumber;

    /// <summary>
    /// Gets the lot number of the supplier, if any.
    /// </summary>
    public string? SupplierLotNumber { get; private set; }

    /// <summary>
    /// Gets the manufacturing date, if known.
    /// </summary>
    public DateOnly? ManufacturingDate { get; private set; }

    /// <summary>
    /// Gets the expiration date, if any.
    /// </summary>
    public DateOnly? ExpirationDate { get; private set; }

    /// <summary>
    /// Gets the best-before date, if any.
    /// </summary>
    public DateOnly? BestBeforeDate { get; private set; }

    /// <summary>
    /// Gets when the lot was received, if known.
    /// </summary>
    public DateTime? ReceivedAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the lot is in quarantine.
    /// </summary>
    public bool IsQuarantined { get; private set; }

    /// <summary>
    /// Gets the compliance status ("released", ...), or <see langword="null"/> when the lot is not under compliance control.
    /// </summary>
    public string? ComplianceStatus { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the dates and the origin of the lot.
    /// </summary>
    /// <param name="supplierLotNumber">The lot number of the supplier.</param>
    /// <param name="manufacturingDate">The manufacturing date.</param>
    /// <param name="expirationDate">The expiration date.</param>
    /// <param name="bestBeforeDate">The best-before date.</param>
    /// <param name="receivedAt">When the lot was received.</param>
    public void SetDates(string? supplierLotNumber, DateOnly? manufacturingDate, DateOnly? expirationDate, DateOnly? bestBeforeDate, DateTime? receivedAt)
    {
        SupplierLotNumber = supplierLotNumber;
        ManufacturingDate = manufacturingDate;
        ExpirationDate = expirationDate;
        BestBeforeDate = bestBeforeDate;
        ReceivedAt = receivedAt;
    }

    /// <summary>
    /// Sets the quarantine and the compliance status of the lot.
    /// </summary>
    /// <param name="isQuarantined">Whether the lot is in quarantine.</param>
    /// <param name="complianceStatus">The compliance status.</param>
    public void SetStatus(bool isQuarantined, string? complianceStatus)
    {
        IsQuarantined = isQuarantined;
        ComplianceStatus = complianceStatus;
    }
}
