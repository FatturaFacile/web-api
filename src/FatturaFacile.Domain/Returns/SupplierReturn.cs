// <copyright file="SupplierReturn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// A return to the supplier (RTV): goods sent back for credit. Shipping takes the goods out of the warehouse; the credit the supplier
/// owes is expected from creation and recorded when it arrives (table "returns_supplier_returns"; Laravel "SupplierReturn").
/// </summary>
/// <param name="supplierId">The supplier.</param>
/// <param name="returnNumber">The return number.</param>
public sealed class SupplierReturn(Guid supplierId, string returnNumber) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The currency of a return that names none.</summary>
    public const string DefaultCurrency = "EUR";

    /// <summary>The length of a currency code.</summary>
    public const int CurrencyLength = 3;

    /// <summary>The maximum length of the return number.</summary>
    public const int NumberMaxLength = 40;

    /// <summary>The maximum length of the carrier and of the tracking number.</summary>
    public const int TransportMaxLength = 100;

    /// <summary>The maximum length of the notes.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>The largest credit.</summary>
    public const decimal MaxCredit = 9_999_999_999m;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the return number ("RTV-2026-0001").</summary>
    public string ReturnNumber { get; } = CatalogText.Required(returnNumber, NumberMaxLength, nameof(returnNumber));

    /// <summary>Gets the supplier the goods go back to.</summary>
    public Guid SupplierId { get; private set; } = supplierId;

    /// <summary>Gets the warehouse the goods leave.</summary>
    public Guid? WarehouseId { get; private set; }

    /// <summary>Gets the return authorisation the goods came back with.</summary>
    public Guid? RmaId { get; private set; }

    /// <summary>Gets the status (see <see cref="SupplierReturnStatuses"/>).</summary>
    public string Status { get; private set; } = SupplierReturnStatuses.Draft;

    /// <summary>Gets the reason code.</summary>
    public string? ReasonCode { get; private set; }

    /// <summary>Gets the carrier.</summary>
    public string? Carrier { get; private set; }

    /// <summary>Gets the tracking number.</summary>
    public string? TrackingNumber { get; private set; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; private set; } = DefaultCurrency;

    /// <summary>Gets the credit the supplier is expected to grant.</summary>
    public decimal CreditExpected { get; private set; }

    /// <summary>Gets the credit the supplier granted.</summary>
    public decimal? CreditReceived { get; private set; }

    /// <summary>Gets when the goods shipped.</summary>
    public DateTime? ShippedAt { get; private set; }

    /// <summary>Gets when the credit was recorded.</summary>
    public DateTime? CreditedAt { get; private set; }

    /// <summary>Gets when the case was closed.</summary>
    public DateTime? ClosedAt { get; private set; }

    /// <summary>Gets when the return was cancelled.</summary>
    public DateTime? CancelledAt { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the supplier, the warehouse, the currency and the credit expected, which only a draft changes.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="warehouseId">The warehouse the goods leave.</param>
    /// <param name="currency">The ISO currency code.</param>
    /// <param name="creditExpected">The credit expected from the supplier.</param>
    /// <exception cref="ArgumentOutOfRangeException">The credit is negative or too large.</exception>
    public void Arrange(Guid supplier, Guid? warehouseId, string currency, decimal creditExpected)
    {
        if (creditExpected is < 0 or > MaxCredit)
        {
            throw new ArgumentOutOfRangeException(nameof(creditExpected), creditExpected, "The credit expected must be between zero and the maximum credit.");
        }

        SupplierId = supplier;
        WarehouseId = warehouseId;
        Currency = CatalogText.Required(currency, CurrencyLength, nameof(currency)).ToUpperInvariant();
        CreditExpected = creditExpected;
    }

    /// <summary>
    /// Sets the return authorisation, the reason and the notes.
    /// </summary>
    /// <param name="rmaId">The return authorisation the goods came back with.</param>
    /// <param name="reasonCode">The reason code.</param>
    /// <param name="notes">The notes.</param>
    public void Describe(Guid? rmaId, string? reasonCode, string? notes)
    {
        RmaId = rmaId;
        ReasonCode = CatalogText.Optional(reasonCode, ReturnReasonCode.CodeMaxLength, nameof(reasonCode));
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }

    /// <summary>
    /// Sets the carrier and the tracking number.
    /// </summary>
    /// <param name="carrier">The carrier.</param>
    /// <param name="trackingNumber">The tracking number.</param>
    public void SetTransport(string? carrier, string? trackingNumber)
    {
        Carrier = CatalogText.Optional(carrier, TransportMaxLength, nameof(carrier));
        TrackingNumber = CatalogText.Optional(trackingNumber, TransportMaxLength, nameof(trackingNumber));
    }

    /// <summary>
    /// Records the shipment of the goods.
    /// </summary>
    /// <param name="at">When.</param>
    /// <param name="warehouseId">The warehouse the goods left.</param>
    public void Ship(DateTime at, Guid warehouseId)
    {
        Status = SupplierReturnStatuses.Shipped;
        WarehouseId = warehouseId;
        ShippedAt = at;
    }

    /// <summary>
    /// Records the credit the supplier granted.
    /// </summary>
    /// <param name="at">When.</param>
    /// <param name="received">The credit.</param>
    /// <exception cref="ArgumentOutOfRangeException">The credit is negative or too large.</exception>
    public void Credit(DateTime at, decimal received)
    {
        if (received is < 0 or > MaxCredit)
        {
            throw new ArgumentOutOfRangeException(nameof(received), received, "The credit received must be between zero and the maximum credit.");
        }

        Status = SupplierReturnStatuses.Credited;
        CreditReceived = received;
        CreditedAt = at;
    }

    /// <summary>
    /// Closes the case.
    /// </summary>
    /// <param name="at">When.</param>
    public void Close(DateTime at)
    {
        Status = SupplierReturnStatuses.Closed;
        ClosedAt = at;
    }

    /// <summary>
    /// Cancels the return.
    /// </summary>
    /// <param name="at">When.</param>
    public void Cancel(DateTime at)
    {
        Status = SupplierReturnStatuses.Cancelled;
        CancelledAt = at;
    }
}
