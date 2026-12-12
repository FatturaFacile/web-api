// <copyright file="AdvanceReplacement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// An advance replacement (cross-shipping): a replacement unit ships at once while the defective unit is expected back within an SLA
/// window; a defective unit that does not come back is invoiced as a penalty (table "returns_advance_replacements"; Laravel
/// "AdvanceReplacement").
/// </summary>
/// <param name="contactId">The customer.</param>
/// <param name="replacementNumber">The replacement number.</param>
/// <param name="faultyProductId">The product of the defective unit.</param>
/// <param name="replacementProductId">The product of the replacement unit.</param>
/// <param name="shippedOn">The day the replacement ships.</param>
/// <param name="slaDays">The days the customer has to send the defective unit back.</param>
public sealed class AdvanceReplacement(Guid contactId, string replacementNumber, Guid faultyProductId, Guid replacementProductId, DateOnly shippedOn, int slaDays)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the replacement number.</summary>
    public const int NumberMaxLength = 40;

    /// <summary>The maximum length of a serial number.</summary>
    public const int SerialMaxLength = 100;

    /// <summary>The maximum length of the notes.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>The length of a currency code.</summary>
    public const int CurrencyLength = 3;

    /// <summary>The maximum length of the number of the penalty invoice.</summary>
    public const int InvoiceNumberMaxLength = 60;

    /// <summary>The currency of a replacement that names none.</summary>
    public const string DefaultCurrency = "EUR";

    /// <summary>The largest SLA window, in days.</summary>
    public const int MaxSlaDays = 365;

    /// <summary>The largest penalty.</summary>
    public const decimal MaxPenalty = 9_999_999_999m;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the replacement number ("XSHP-2026-0001").</summary>
    public string ReplacementNumber { get; } = CatalogText.Required(replacementNumber, NumberMaxLength, nameof(replacementNumber));

    /// <summary>Gets the customer return the replacement answers.</summary>
    public Guid? CustomerReturnId { get; private set; }

    /// <summary>Gets the return authorisation the replacement answers.</summary>
    public Guid? RmaId { get; private set; }

    /// <summary>Gets the customer.</summary>
    public Guid ContactId { get; } = contactId;

    /// <summary>Gets the invoice of the defective unit.</summary>
    public Guid? OriginalInvoiceId { get; private set; }

    /// <summary>Gets the product of the defective unit.</summary>
    public Guid FaultyProductId { get; } = faultyProductId;

    /// <summary>Gets the serial number of the defective unit.</summary>
    public string? FaultySerialNumber { get; private set; }

    /// <summary>Gets the product of the replacement unit.</summary>
    public Guid ReplacementProductId { get; } = replacementProductId;

    /// <summary>Gets the serial number of the replacement unit.</summary>
    public string? ReplacementSerialNumber { get; private set; }

    /// <summary>Gets the kind of unit shipped (see <see cref="ReplacementUnitTypes"/>).</summary>
    public string ReplacementUnitType { get; private set; } = ReplacementUnitTypes.New;

    /// <summary>Gets the refurbished item shipped.</summary>
    public Guid? RefurbishedItemId { get; private set; }

    /// <summary>Gets the quantity shipped.</summary>
    public decimal Quantity { get; private set; } = 1m;

    /// <summary>Gets the warehouse the replacement left.</summary>
    public Guid? WarehouseId { get; private set; }

    /// <summary>Gets the stock movement of the shipment.</summary>
    public Guid? OutboundStockMovementId { get; private set; }

    /// <summary>Gets the status (see <see cref="AdvanceReplacementStatuses"/>).</summary>
    public string Status { get; private set; } = AdvanceReplacementStatuses.PendingDefectiveReturn;

    /// <summary>Gets the day the replacement shipped.</summary>
    public DateOnly ShippedOn { get; } = shippedOn;

    /// <summary>Gets the days the customer has to send the defective unit back.</summary>
    public int SlaDays { get; } = slaDays is >= 1 and <= MaxSlaDays
        ? slaDays
        : throw new ArgumentOutOfRangeException(nameof(slaDays), slaDays, "The SLA window must be between 1 and 365 days.");

    /// <summary>Gets the last day the defective unit can come back without penalty.</summary>
    public DateOnly ReturnDueOn { get; } = shippedOn.AddDays(slaDays);

    /// <summary>Gets when the defective unit came back.</summary>
    public DateTime? DefectiveReceivedAt { get; private set; }

    /// <summary>Gets the penalty invoiced when the defective unit does not come back.</summary>
    public decimal PenaltyAmount { get; private set; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; private set; } = DefaultCurrency;

    /// <summary>Gets the invoice of the penalty.</summary>
    public Guid? PenaltyInvoiceId { get; private set; }

    /// <summary>Gets the number of the invoice of the penalty.</summary>
    public string? PenaltyInvoiceNumber { get; private set; }

    /// <summary>Gets when the penalty was invoiced.</summary>
    public DateTime? BilledAt { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the customer return, the return authorisation and the invoice the replacement refers to.
    /// </summary>
    /// <param name="customerReturnId">The customer return.</param>
    /// <param name="rmaId">The return authorisation.</param>
    /// <param name="originalInvoiceId">The invoice of the defective unit.</param>
    public void SetSources(Guid? customerReturnId, Guid? rmaId, Guid? originalInvoiceId)
    {
        CustomerReturnId = customerReturnId;
        RmaId = rmaId;
        OriginalInvoiceId = originalInvoiceId;
    }

    /// <summary>
    /// Sets the units and the quantity shipped.
    /// </summary>
    /// <param name="faultySerialNumber">The serial number of the defective unit.</param>
    /// <param name="replacementSerialNumber">The serial number of the replacement unit.</param>
    /// <param name="unitType">The kind of unit shipped.</param>
    /// <param name="refurbishedItemId">The refurbished item shipped.</param>
    /// <param name="quantity">The quantity shipped.</param>
    /// <exception cref="ArgumentOutOfRangeException">The unit type is unknown or the quantity is not positive.</exception>
    public void Describe(string? faultySerialNumber, string? replacementSerialNumber, string unitType, Guid? refurbishedItemId, decimal quantity)
    {
        if (!ReplacementUnitTypes.All.Contains(unitType, StringComparer.Ordinal))
        {
            throw new ArgumentOutOfRangeException(nameof(unitType), unitType, "Unknown unit type.");
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        FaultySerialNumber = CatalogText.Optional(faultySerialNumber, SerialMaxLength, nameof(faultySerialNumber));
        ReplacementSerialNumber = CatalogText.Optional(replacementSerialNumber, SerialMaxLength, nameof(replacementSerialNumber));
        ReplacementUnitType = unitType;
        RefurbishedItemId = refurbishedItemId;
        Quantity = quantity;
    }

    /// <summary>
    /// Sets the penalty and the notes.
    /// </summary>
    /// <param name="penaltyAmount">The penalty invoiced when the defective unit does not come back.</param>
    /// <param name="currency">The ISO currency code.</param>
    /// <param name="notes">The notes.</param>
    /// <exception cref="ArgumentOutOfRangeException">The penalty is out of range.</exception>
    public void SetPenalty(decimal penaltyAmount, string currency, string? notes)
    {
        if (penaltyAmount is < 0 or > MaxPenalty)
        {
            throw new ArgumentOutOfRangeException(nameof(penaltyAmount), penaltyAmount, "The penalty must be between zero and the maximum penalty.");
        }

        PenaltyAmount = penaltyAmount;
        Currency = CatalogText.Required(currency, CurrencyLength, nameof(currency)).ToUpperInvariant();
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }

    /// <summary>
    /// Records the shipment of the replacement.
    /// </summary>
    /// <param name="warehouseId">The warehouse the replacement left.</param>
    /// <param name="movementId">The stock movement, when the product moves stock.</param>
    public void RecordShipment(Guid warehouseId, Guid? movementId)
    {
        WarehouseId = warehouseId;
        OutboundStockMovementId = movementId;
    }

    /// <summary>
    /// Records that the defective unit came back, which closes the commitment without penalty.
    /// </summary>
    /// <param name="at">When.</param>
    /// <param name="notes">The new notes, or <see langword="null"/> to keep the old ones.</param>
    public void ReceiveDefective(DateTime at, string? notes)
    {
        Status = AdvanceReplacementStatuses.DefectiveReceived;
        DefectiveReceivedAt = at;
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes)) ?? Notes;
    }

    /// <summary>
    /// Records the penalty invoice of a defective unit that did not come back.
    /// </summary>
    /// <param name="at">When.</param>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="invoiceNumber">The number of the invoice.</param>
    public void BillOverdue(DateTime at, Guid invoiceId, string invoiceNumber)
    {
        Status = AdvanceReplacementStatuses.OverdueBilled;
        PenaltyInvoiceId = invoiceId;
        PenaltyInvoiceNumber = CatalogText.Required(invoiceNumber, InvoiceNumberMaxLength, nameof(invoiceNumber));
        BilledAt = at;
    }

    /// <summary>
    /// Determines whether the defective unit is late: still expected after its due date.
    /// </summary>
    /// <param name="today">Today.</param>
    /// <returns><see langword="true"/> for a pending replacement past its due date.</returns>
    public bool IsOverdue(DateOnly today) => string.Equals(Status, AdvanceReplacementStatuses.PendingDefectiveReturn, StringComparison.Ordinal) && ReturnDueOn < today;
}
