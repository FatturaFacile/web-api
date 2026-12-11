// <copyright file="StockSerialNumber.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A serial number of a stock item (table "stock_serial_numbers"). This is the part of the legacy table the inventory slices
/// need so far (identity, status and position); the serial slice extends it.
/// </summary>
/// <param name="stockItemId">The stock item.</param>
/// <param name="serialNumber">The serial number (at most 100 characters, unique per item and tenant).</param>
public sealed class StockSerialNumber(Guid stockItemId, string serialNumber) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of a serial number.
    /// </summary>
    public const int SerialNumberMaxLength = 100;

    /// <summary>
    /// The status of a serial number that is in stock.
    /// </summary>
    public const string InStock = "in_stock";

    /// <summary>
    /// The status of a serial number that is being repaired.
    /// </summary>
    public const string InRepair = "in_repair";

    /// <summary>
    /// The status of a serial number that was handed to a customer.
    /// </summary>
    public const string Delivered = "delivered";

    /// <summary>
    /// The status of a serial number that is set aside for an order.
    /// </summary>
    public const string Reserved = "reserved";

    /// <summary>
    /// The status of a serial number that was installed at the customer.
    /// </summary>
    public const string Installed = "installed";

    /// <summary>
    /// The status of a serial number that was scrapped.
    /// </summary>
    public const string Scrapped = "scrapped";

    /// <summary>
    /// The lifecycle statuses a client can set.
    /// </summary>
    public static readonly IReadOnlyList<string> Statuses = [InStock, Reserved, Delivered, Installed, Scrapped, InRepair];

    /// <summary>
    /// The compliance statuses a client can set on a serial number.
    /// </summary>
    public static readonly IReadOnlyList<string> ComplianceStatuses = [StockLot.ComplianceReleased, StockLot.ComplianceQuarantine, StockLot.ComplianceBlocked];

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the stock item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the serial number.
    /// </summary>
    public string SerialNumber { get; } = serialNumber;

    /// <summary>
    /// Gets the status: "in_stock", "reserved", "delivered", "installed" or "scrapped".
    /// </summary>
    public string Status { get; private set; } = InStock;

    /// <summary>
    /// Gets the bin the serial number is in, if any.
    /// </summary>
    public Guid? CurrentWarehouseBinId { get; private set; }

    /// <summary>
    /// Gets the lot, if any.
    /// </summary>
    public Guid? LotId { get; private set; }

    /// <summary>
    /// Gets the compliance status of the serial number ("released", "quarantine", "blocked"), or <see langword="null"/> when it
    /// was never restricted.
    /// </summary>
    public string? ComplianceStatus { get; private set; }

    /// <summary>
    /// Gets why the serial number is blocked or quarantined, if it is.
    /// </summary>
    public string? BlockReason { get; private set; }

    /// <summary>
    /// Gets when the serial number was blocked or quarantined, if it is.
    /// </summary>
    public DateTime? BlockedAt { get; private set; }

    /// <summary>
    /// Gets the user that blocked or quarantined the serial number, if it is.
    /// </summary>
    public Guid? BlockedBy { get; private set; }

    /// <summary>
    /// Gets the start of the warranty, if any.
    /// </summary>
    public DateOnly? WarrantyStartDate { get; private set; }

    /// <summary>
    /// Gets the end of the warranty, if any.
    /// </summary>
    public DateOnly? WarrantyEndDate { get; private set; }

    /// <summary>
    /// Gets the customer the serial number was sold to, if any.
    /// </summary>
    public Guid? ContactId { get; private set; }

    /// <summary>
    /// Gets the purchase date, if any.
    /// </summary>
    public DateOnly? PurchaseDate { get; private set; }

    /// <summary>
    /// Gets the purchase value, if any.
    /// </summary>
    public decimal? PurchaseValue { get; private set; }

    /// <summary>
    /// Gets the currency of the purchase value, if any.
    /// </summary>
    public string? PurchaseCurrency { get; private set; }

    /// <summary>
    /// Gets the warranty terms, if any.
    /// </summary>
    public string? WarrantyTerms { get; private set; }

    /// <summary>
    /// Gets the warehouse the serial number is in, if any.
    /// </summary>
    public Guid? CurrentWarehouseId { get; private set; }

    /// <summary>
    /// Gets the warranty period in months, if one was entered.
    /// </summary>
    public int? WarrantyMonths { get; private set; }

    /// <summary>
    /// Gets the delivery note the serial number left with, if any.
    /// </summary>
    public Guid? SalesDeliveryNoteId { get; private set; }

    /// <summary>
    /// Gets the invoice the serial number was sold with, if any.
    /// </summary>
    public Guid? InvoiceId { get; private set; }

    /// <summary>
    /// Gets the notes, if any.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the serial number is quarantined or blocked.
    /// </summary>
    public bool IsRestricted =>
        string.Equals(ComplianceStatus, StockLot.ComplianceQuarantine, StringComparison.Ordinal)
        || string.Equals(ComplianceStatus, StockLot.ComplianceBlocked, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the warehouse the serial number is in.
    /// </summary>
    /// <param name="warehouseId">The warehouse, or <see langword="null"/>.</param>
    public void LocateIn(Guid? warehouseId) => CurrentWarehouseId = warehouseId;

    /// <summary>
    /// Sets the lot.
    /// </summary>
    /// <param name="lotId">The lot, or <see langword="null"/>.</param>
    public void SetLot(Guid? lotId) => LotId = lotId;

    /// <summary>
    /// Sets the bin.
    /// </summary>
    /// <param name="binId">The bin, or <see langword="null"/>.</param>
    public void SetBin(Guid? binId) => CurrentWarehouseBinId = binId;

    /// <summary>
    /// Sets the warranty period in months.
    /// </summary>
    /// <param name="months">The months, or <see langword="null"/>.</param>
    public void SetWarrantyMonths(int? months) => WarrantyMonths = months;

    /// <summary>
    /// Sets the warranty terms.
    /// </summary>
    /// <param name="terms">The terms, or <see langword="null"/>.</param>
    public void SetWarrantyTerms(string? terms) => WarrantyTerms = terms;

    /// <summary>
    /// Sets the customer the serial number was sold to.
    /// </summary>
    /// <param name="contactId">The customer, or <see langword="null"/>.</param>
    public void SetCustomer(Guid? contactId) => ContactId = contactId;

    /// <summary>
    /// Sets the purchase data.
    /// </summary>
    /// <param name="purchaseDate">The purchase date.</param>
    /// <param name="purchaseValue">The purchase value.</param>
    /// <param name="purchaseCurrency">The currency of the purchase value.</param>
    public void SetPurchase(DateOnly? purchaseDate, decimal? purchaseValue, string? purchaseCurrency)
    {
        PurchaseDate = purchaseDate;
        PurchaseValue = purchaseValue;
        PurchaseCurrency = purchaseCurrency;
    }

    /// <summary>
    /// Sets the documents the serial number left with.
    /// </summary>
    /// <param name="deliveryNoteId">The delivery note, or <see langword="null"/>.</param>
    /// <param name="invoiceId">The invoice, or <see langword="null"/>.</param>
    public void SetDocuments(Guid? deliveryNoteId, Guid? invoiceId)
    {
        SalesDeliveryNoteId = deliveryNoteId;
        InvoiceId = invoiceId;
    }

    /// <summary>
    /// Sets the notes.
    /// </summary>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetNotes(string? notes) => Notes = notes;

    /// <summary>
    /// Sets the compliance status without touching the reason of the block.
    /// </summary>
    /// <param name="status">The status.</param>
    public void SetCompliance(string? status) => ComplianceStatus = status;

    /// <summary>
    /// Sets the status and the position of the serial number.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <param name="binId">The bin.</param>
    /// <param name="lotId">The lot.</param>
    public void Place(string status, Guid? binId, Guid? lotId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        Status = status;
        CurrentWarehouseBinId = binId;
        LotId = lotId;
    }

    /// <summary>
    /// Restricts the serial number because its lot was blocked or quarantined.
    /// </summary>
    /// <param name="status">The restricted status.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="userId">The user.</param>
    /// <param name="now">The current UTC time.</param>
    public void Restrict(string status, string? reason, Guid? userId, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        ComplianceStatus = status;
        BlockReason = reason;
        BlockedAt = now;
        BlockedBy = userId;
    }

    /// <summary>
    /// Releases the serial number and clears the block.
    /// </summary>
    public void ClearRestriction()
    {
        ComplianceStatus = StockLot.ComplianceReleased;
        BlockReason = null;
        BlockedAt = null;
        BlockedBy = null;
    }

    /// <summary>
    /// Sets the warranty period.
    /// </summary>
    /// <param name="start">The start of the warranty.</param>
    /// <param name="end">The end of the warranty.</param>
    public void SetWarranty(DateOnly? start, DateOnly? end)
    {
        WarrantyStartDate = start;
        WarrantyEndDate = end;
    }

    /// <summary>
    /// Records the sale of the serial number to a customer.
    /// </summary>
    /// <param name="contactId">The customer.</param>
    /// <param name="purchaseDate">The purchase date.</param>
    /// <param name="purchaseValue">The purchase value.</param>
    /// <param name="purchaseCurrency">The currency of the purchase value.</param>
    /// <param name="warrantyTerms">The warranty terms.</param>
    public void RecordSale(Guid? contactId, DateOnly? purchaseDate, decimal? purchaseValue, string? purchaseCurrency, string? warrantyTerms)
    {
        ContactId = contactId;
        PurchaseDate = purchaseDate;
        PurchaseValue = purchaseValue;
        PurchaseCurrency = purchaseCurrency;
        WarrantyTerms = warrantyTerms;
    }

    /// <summary>
    /// Sets the status without moving the serial number.
    /// </summary>
    /// <param name="status">The status.</param>
    public void SetStatus(string status)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        Status = status;
    }
}
