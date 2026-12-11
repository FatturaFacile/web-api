// <copyright file="RepairOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A repair order (table "repair_orders"): a customer hands in a serial-numbered item with a fault; the order follows it from the
/// intake to the delivery, with the spare parts taken from stock.
/// </summary>
/// <param name="repairNumber">The number of the repair.</param>
/// <param name="stockSerialNumberId">The serial number that is repaired.</param>
/// <param name="stockItemId">The item of the serial number.</param>
/// <param name="contactId">The customer.</param>
/// <param name="faultDescription">The fault the customer reports.</param>
/// <param name="receivedAt">When the item was received.</param>
public sealed class RepairOrder(string repairNumber, Guid stockSerialNumberId, Guid stockItemId, Guid contactId, string faultDescription, DateTime receivedAt)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of an item that was just received.
    /// </summary>
    public const string Received = "received";

    /// <summary>
    /// The status of an item being diagnosed.
    /// </summary>
    public const string Diagnosing = "diagnosing";

    /// <summary>
    /// The status of a repair that waits for spare parts.
    /// </summary>
    public const string WaitingParts = "waiting_parts";

    /// <summary>
    /// The status of an item being repaired.
    /// </summary>
    public const string Repairing = "repairing";

    /// <summary>
    /// The status of a repaired item that waits to be handed back.
    /// </summary>
    public const string Ready = "ready";

    /// <summary>
    /// The status of an item handed back to the customer.
    /// </summary>
    public const string Delivered = "delivered";

    /// <summary>
    /// The status of a repair that was cancelled.
    /// </summary>
    public const string Cancelled = "cancelled";

    /// <summary>
    /// The maximum length of a fault description, diagnosis or resolution.
    /// </summary>
    public const int TextMaxLength = 5000;

    /// <summary>
    /// The statuses a repair can be moved to.
    /// </summary>
    public static readonly IReadOnlyList<string> TargetStatuses = [Diagnosing, WaitingParts, Repairing, Ready, Delivered, Cancelled];

    /// <summary>
    /// The statuses that take no more spare parts.
    /// </summary>
    public static readonly IReadOnlyList<string> ClosedForParts = [Ready, Delivered, Cancelled];

    /// <summary>
    /// The statuses of a repair that is over.
    /// </summary>
    public static readonly IReadOnlyList<string> Finished = [Delivered, Cancelled];

    private static readonly Dictionary<string, string[]> Transitions = new(StringComparer.Ordinal)
    {
        [Received] = [Diagnosing, Cancelled],
        [Diagnosing] = [WaitingParts, Repairing, Ready, Cancelled],
        [WaitingParts] = [Repairing, Cancelled],
        [Repairing] = [WaitingParts, Ready, Cancelled],
        [Ready] = [Delivered],
        [Delivered] = [],
        [Cancelled] = [],
    };

    private RepairOrder()
        : this(string.Empty, Guid.Empty, Guid.Empty, Guid.Empty, string.Empty, DateTime.UnixEpoch)
    {
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the number of the repair.
    /// </summary>
    public string RepairNumber { get; } = repairNumber;

    /// <summary>
    /// Gets the serial number that is repaired.
    /// </summary>
    public Guid StockSerialNumberId { get; } = stockSerialNumberId;

    /// <summary>
    /// Gets the item of the serial number.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the customer.
    /// </summary>
    public Guid ContactId { get; } = contactId;

    /// <summary>
    /// Gets the purchase value of the item, copied from the serial number at the intake.
    /// </summary>
    public decimal? PurchaseValue { get; private set; }

    /// <summary>
    /// Gets the currency of the purchase value.
    /// </summary>
    public string? PurchaseCurrency { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the warranty covered the day of the intake.
    /// </summary>
    public bool IsUnderWarranty { get; private set; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = Received;

    /// <summary>
    /// Gets the fault the customer reports.
    /// </summary>
    public string FaultDescription { get; } = faultDescription;

    /// <summary>
    /// Gets the diagnosis.
    /// </summary>
    public string? Diagnosis { get; private set; }

    /// <summary>
    /// Gets the resolution.
    /// </summary>
    public string? Resolution { get; private set; }

    /// <summary>
    /// Gets the labour amount.
    /// </summary>
    public decimal LabourAmount { get; private set; }

    /// <summary>
    /// Gets the cost of the spare parts used.
    /// </summary>
    public decimal PartsAmount { get; private set; }

    /// <summary>
    /// Gets when the item was received.
    /// </summary>
    public DateTime ReceivedAt { get; } = receivedAt;

    /// <summary>
    /// Gets when the item was handed back.
    /// </summary>
    public DateTime? DeliveredAt { get; private set; }

    /// <summary>
    /// Gets the sales invoice of the repair, if it was invoiced.
    /// </summary>
    public Guid? InvoiceId { get; private set; }

    /// <summary>
    /// Gets when the repair was invoiced.
    /// </summary>
    public DateTime? InvoicedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Copies the purchase of the serial number and whether the warranty applied at the intake.
    /// </summary>
    /// <param name="purchaseValue">The purchase value.</param>
    /// <param name="purchaseCurrency">The currency.</param>
    /// <param name="isUnderWarranty">Whether the warranty covered the intake.</param>
    public void Intake(decimal? purchaseValue, string? purchaseCurrency, bool isUnderWarranty)
    {
        PurchaseValue = purchaseValue;
        PurchaseCurrency = purchaseCurrency;
        IsUnderWarranty = isUnderWarranty;
    }

    /// <summary>
    /// Determines whether the repair may move to a status.
    /// </summary>
    /// <param name="target">The new status.</param>
    /// <returns><see langword="true"/> when the step is allowed.</returns>
    public bool CanMoveTo(string target) =>
        Transitions.TryGetValue(Status, out var allowed) && allowed.Contains(target, StringComparer.Ordinal);

    /// <summary>
    /// Moves the repair to a status and records the notes that were sent.
    /// </summary>
    /// <param name="target">The new status.</param>
    /// <param name="diagnosis">The diagnosis, when sent.</param>
    /// <param name="resolution">The resolution, when sent.</param>
    /// <param name="labourAmount">The labour amount, when sent.</param>
    /// <param name="now">The current UTC time.</param>
    public void Advance(string target, string? diagnosis, string? resolution, decimal? labourAmount, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(target);
        Status = target;
        Diagnosis = diagnosis ?? Diagnosis;
        Resolution = resolution ?? Resolution;
        LabourAmount = labourAmount ?? LabourAmount;
        DeliveredAt = string.Equals(target, Delivered, StringComparison.Ordinal) ? now : DeliveredAt;
    }

    /// <summary>
    /// Adds the cost of a spare part to the parts amount.
    /// </summary>
    /// <param name="amount">The cost of the part.</param>
    public void AddPartsAmount(decimal amount) => PartsAmount += amount;

    /// <summary>
    /// Records the sales invoice of the repair.
    /// </summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="invoicedAt">When the repair was invoiced.</param>
    public void MarkInvoiced(Guid invoiceId, DateTime invoicedAt)
    {
        InvoiceId = invoiceId;
        InvoicedAt = invoicedAt;
    }
}
