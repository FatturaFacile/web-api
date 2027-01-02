// <copyright file="PurchaseOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Purchases;

/// <summary>
/// A purchase order to a supplier (table "purchase_orders", shared with the procurement module). The number comes from the
/// gapless "purchase_order" series, the totals are computed from the lines and the status follows
/// <see cref="PurchaseOrderStatus.Machine"/>.
/// </summary>
/// <param name="supplierId">The supplier contact.</param>
/// <param name="orderNumber">The number taken from the order series.</param>
/// <param name="date">The document date.</param>
/// <param name="currency">The ISO 4217 currency code (three characters).</param>
public sealed class PurchaseOrder(Guid supplierId, string orderNumber, DateOnly date, string currency) : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The code of an invalid status change.
    /// </summary>
    public const string InvalidStatusTransitionCode = "invalid_purchase_order_status_transition";

    /// <summary>
    /// The maximum length of the order number.
    /// </summary>
    public const int NumberMaxLength = 255;

    /// <summary>
    /// The maximum length of the notes a request may send.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// The order type of every order written by the purchasing API.
    /// </summary>
    public const string StandardOrderType = "standard";

    /// <summary>
    /// The shipping address of an order that has none.
    /// </summary>
    public const string EmptyShippingAddress = "{}";

    /// <summary>
    /// The maximum length of the payment terms code.
    /// </summary>
    public const int PaymentTermsCodeMaxLength = 50;

    /// <summary>
    /// The maximum length of the incoterm and of the exchange rate source.
    /// </summary>
    public const int SourceMaxLength = 50;

    /// <summary>
    /// The maximum length of the number the supplier gave to its confirmation.
    /// </summary>
    public const int SupplierConfirmationNumberMaxLength = 100;

    /// <summary>
    /// The decimal places of the exchange rate.
    /// </summary>
    public const int ExchangeRateScale = 6;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the print language of the document.</summary>
    public string? Locale { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the supplier contact.
    /// </summary>
    public Guid SupplierId { get; private set; } = supplierId;

    /// <summary>
    /// Gets the internal purchase request the order was raised from (owned by the procurement module).
    /// </summary>
    public Guid? PurchaseRequestId { get; }

    /// <summary>
    /// Gets the number taken from the order series.
    /// </summary>
    public string OrderNumber { get; } = CatalogText.Required(orderNumber, NumberMaxLength, nameof(orderNumber));

    /// <summary>
    /// Gets the document date.
    /// </summary>
    public DateOnly Date { get; private set; } = date;

    /// <summary>
    /// Gets the date the supplier has to deliver by, when any.
    /// </summary>
    public DateOnly? DeliveryDueDate { get; private set; }

    /// <summary>
    /// Gets the workflow status (see <see cref="PurchaseOrderStatus"/>).
    /// </summary>
    public string Status { get; private set; } = PurchaseOrderStatus.Draft;

    /// <summary>
    /// Gets the ISO 4217 currency code.
    /// </summary>
    public string Currency { get; private set; } = NormalizeCurrency(currency);

    /// <summary>
    /// Gets the net total.
    /// </summary>
    public decimal TotalNet { get; private set; }

    /// <summary>
    /// Gets the total VAT.
    /// </summary>
    public decimal TotalTax { get; private set; }

    /// <summary>
    /// Gets the grand total including VAT.
    /// </summary>
    public decimal TotalGross { get; private set; }

    /// <summary>
    /// Gets the net amount the procurement module reads (the same figure as <see cref="TotalNet"/>).
    /// </summary>
    public decimal NetAmount { get; private set; }

    /// <summary>
    /// Gets the tax amount the procurement module reads (the same figure as <see cref="TotalTax"/>).
    /// </summary>
    public decimal TaxAmount { get; private set; }

    /// <summary>
    /// Gets the total amount the procurement module reads (the same figure as <see cref="TotalGross"/>).
    /// </summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>
    /// Gets the order type of the procurement module.
    /// </summary>
    public string OrderType { get; private set; } = StandardOrderType;

    /// <summary>
    /// Gets the exchange rate to the accounting currency (owned by the procurement module, one by default).
    /// </summary>
    public decimal ExchangeRate { get; private set; } = 1m;

    /// <summary>
    /// Gets the notes shown on the document.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the branch the order is placed for (a column of the procurement module).
    /// </summary>
    public Guid? BranchId { get; private set; }

    /// <summary>
    /// Gets the department the order is placed for.
    /// </summary>
    public Guid? DepartmentId { get; private set; }

    /// <summary>
    /// Gets the cost center the spend is booked on.
    /// </summary>
    public Guid? CostCenterId { get; private set; }

    /// <summary>
    /// Gets the project the order belongs to.
    /// </summary>
    public Guid? ProjectId { get; private set; }

    /// <summary>
    /// Gets the framework agreement the order releases (a call-off), when any.
    /// </summary>
    public Guid? SupplierContractId { get; private set; }

    /// <summary>
    /// Gets the purchase requisition of the procurement module the order was raised from.
    /// </summary>
    public Guid? PurchaseRequisitionId { get; private set; }

    /// <summary>
    /// Gets the purchase order number of the procurement module (the same figure as <see cref="OrderNumber"/>).
    /// </summary>
    public string? PoNumber { get; private set; }

    /// <summary>
    /// Gets the date the supplier is expected to deliver by (the same day as <see cref="DeliveryDueDate"/>).
    /// </summary>
    public DateOnly? ExpectedDeliveryDate { get; private set; }

    /// <summary>
    /// Gets the amount committed on the budget while the order is encumbered.
    /// </summary>
    public decimal BudgetCommittedAmount { get; private set; }

    /// <summary>
    /// Gets the payment terms code.
    /// </summary>
    public string? PaymentTermsCode { get; private set; }

    /// <summary>
    /// Gets the incoterm.
    /// </summary>
    public string? Incoterms { get; private set; }

    /// <summary>
    /// Gets the shipping address as JSON (an object or a list; "{}" when none).
    /// </summary>
    public string ShippingAddress { get; private set; } = EmptyShippingAddress;

    /// <summary>
    /// Gets a value indicating whether the order amount is committed on the budget.
    /// </summary>
    public bool IsBudgetEncumbered { get; private set; }

    /// <summary>
    /// Gets a value indicating whether an approval locks the order against changes.
    /// </summary>
    public bool IsLocked { get; private set; }

    /// <summary>
    /// Gets the moment the order was submitted for approval.
    /// </summary>
    public DateTime? SubmittedAt { get; private set; }

    /// <summary>
    /// Gets the moment the order was approved.
    /// </summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>
    /// Gets the user who approved the order.
    /// </summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>
    /// Gets the moment the order was sent to the supplier.
    /// </summary>
    public DateTime? SentAt { get; private set; }

    /// <summary>
    /// Gets the moment the order was closed.
    /// </summary>
    public DateTime? ClosedAt { get; private set; }

    /// <summary>
    /// Gets the latest approval workflow instance of the order.
    /// </summary>
    public Guid? WorkflowInstanceId { get; private set; }

    /// <summary>
    /// Gets the request for quotation the order was awarded from.
    /// </summary>
    public Guid? RfqId { get; private set; }

    /// <summary>
    /// Gets the sales order of a dropshipment.
    /// </summary>
    public Guid? SalesOrderId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the order is delivered straight to the customer.
    /// </summary>
    public bool IsDropship { get; private set; }

    /// <summary>
    /// Gets the kind of the document the order was generated from.
    /// </summary>
    public string? SourceType { get; private set; }

    /// <summary>
    /// Gets the identifier of the document the order was generated from.
    /// </summary>
    public string? SourceId { get; private set; }

    /// <summary>
    /// Gets the channel the order was dispatched through.
    /// </summary>
    public string? DispatchChannel { get; private set; }

    /// <summary>
    /// Gets the number the supplier gave to the confirmation of the order.
    /// </summary>
    public string? SupplierConfirmationNumber { get; private set; }

    /// <summary>
    /// Gets the moment the supplier confirmed the order.
    /// </summary>
    public DateTime? ConfirmedAt { get; private set; }

    /// <summary>
    /// Gets the delivery date the supplier promised.
    /// </summary>
    public DateOnly? PromisedDeliveryDate { get; private set; }

    /// <summary>
    /// Gets the day of the exchange rate.
    /// </summary>
    public DateOnly? ExchangeRateDate { get; private set; }

    /// <summary>
    /// Gets the source of the exchange rate (see <see cref="PurchaseOrderExchangeSources"/>).
    /// </summary>
    public string? ExchangeRateSource { get; private set; }

    /// <summary>
    /// Gets the number of reminders sent to the supplier.
    /// </summary>
    public int ReminderCount { get; private set; }

    /// <summary>
    /// Gets the moment of the last reminder.
    /// </summary>
    public DateTime? LastReminderAt { get; private set; }

    /// <summary>
    /// Gets the revision of the supplier collaboration on the order. It is a concurrency token: of two confirmations or
    /// shipping notice submissions taken at the same time, only the first one is saved.
    /// </summary>
    public int CollaborationRevision { get; private set; }

    /// <summary>Moves the collaboration revision forward, so that a concurrent change of the same kind is refused.</summary>
    public void ReviseCollaboration() => CollaborationRevision++;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the print language of the document.</summary>
    /// <param name="locale">The locale code.</param>
    public void SetLocale(string? locale) => Locale = CatalogText.Optional(locale, 10, nameof(locale));

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Changes the supplier.
    /// </summary>
    /// <param name="supplierId">The supplier contact.</param>
    public void ChangeSupplier(Guid supplierId) => SupplierId = supplierId;

    /// <summary>
    /// Changes the document date.
    /// </summary>
    /// <param name="date">The date.</param>
    public void ChangeDate(DateOnly date) => Date = date;

    /// <summary>
    /// Changes the currency.
    /// </summary>
    /// <param name="currency">The ISO 4217 code (three characters).</param>
    public void ChangeCurrency(string currency) => Currency = NormalizeCurrency(currency);

    /// <summary>
    /// Sets the delivery due date.
    /// </summary>
    /// <param name="dueDate">The date, or <see langword="null"/>.</param>
    public void SetDeliveryDueDate(DateOnly? dueDate)
    {
        DeliveryDueDate = dueDate;
        ExpectedDeliveryDate = dueDate;
    }

    /// <summary>
    /// Sets the notes.
    /// </summary>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetNotes(string? notes) => Notes = CatalogText.Optional(notes, int.MaxValue, nameof(notes));

    /// <summary>
    /// Stores the totals computed from the lines, and the same figures in the columns the procurement module reads.
    /// </summary>
    /// <param name="totalNet">The net total.</param>
    /// <param name="totalTax">The total VAT.</param>
    /// <param name="totalGross">The grand total.</param>
    public void SetTotals(decimal totalNet, decimal totalTax, decimal totalGross)
    {
        TotalNet = totalNet;
        TotalTax = totalTax;
        TotalGross = totalGross;
        NetAmount = totalNet;
        TaxAmount = totalTax;
        TotalAmount = totalGross;
    }

    /// <summary>
    /// Moves the order to another status; staying in the same status is allowed.
    /// </summary>
    /// <param name="status">The target status.</param>
    /// <exception cref="BusinessRuleViolationException">The state machine does not allow the move.</exception>
    public void ChangeStatus(string status)
    {
        ArgumentNullException.ThrowIfNull(status);
        if (!PurchaseOrderStatus.Machine.Allows(Status, status))
        {
            throw new BusinessRuleViolationException(
                InvalidStatusTransitionCode,
                $"A purchase order cannot move from {Status} to {status}.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = Status, ["to"] = status });
        }

        Status = status;
    }

    /// <summary>
    /// Sends the order to the supplier (the confirmation of the purchasing API).
    /// </summary>
    /// <exception cref="BusinessRuleViolationException">The order cannot be sent from its status.</exception>
    public void Send() => ChangeStatus(PurchaseOrderStatus.Sent);

    /// <summary>
    /// Records a goods receipt from the received quantities of the lines: every line received completes the order, else it
    /// is partially received.
    /// </summary>
    /// <param name="lines">The lines of the order, with the quantities received so far.</param>
    /// <exception cref="BusinessRuleViolationException">The order cannot move to the resulting status.</exception>
    public void RecordReceipt(IReadOnlyCollection<PurchaseOrderItem> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var complete = lines.All(line => line.QuantityReceived >= line.Quantity);
        ChangeStatus(complete ? PurchaseOrderStatus.Received : PurchaseOrderStatus.PartiallyReceived);
    }

    /// <summary>
    /// Sets the type of the order.
    /// </summary>
    /// <param name="orderType">The type (see <see cref="PurchaseOrderTypes"/>).</param>
    /// <exception cref="ArgumentOutOfRangeException">The type is not known.</exception>
    public void SetOrderType(string orderType) =>
        OrderType = PurchaseOrderTypes.IsValid(orderType) || string.Equals(orderType, PurchaseOrderTypes.Dropship, StringComparison.Ordinal)
            ? orderType
            : throw new ArgumentOutOfRangeException(nameof(orderType), orderType, "Unknown purchase order type.");

    /// <summary>
    /// Sets the exchange rate to the accounting currency.
    /// </summary>
    /// <param name="rate">The rate (greater than zero).</param>
    /// <param name="day">The day of the rate, or <see langword="null"/>.</param>
    /// <param name="source">The source of the rate, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The rate is not greater than zero.</exception>
    public void SetExchange(decimal rate, DateOnly? day, string? source)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(rate, 0m);
        ExchangeRate = decimal.Round(rate, ExchangeRateScale, MidpointRounding.AwayFromZero);
        ExchangeRateDate = day;
        ExchangeRateSource = CatalogText.Optional(source, SourceMaxLength, nameof(source));
    }

    /// <summary>
    /// Sets the organisational dimensions of the order.
    /// </summary>
    /// <param name="branchId">The branch.</param>
    /// <param name="departmentId">The department.</param>
    /// <param name="costCenterId">The cost center.</param>
    /// <param name="projectId">The project.</param>
    public void SetDimensions(Guid? branchId, Guid? departmentId, Guid? costCenterId, Guid? projectId)
    {
        BranchId = branchId;
        DepartmentId = departmentId;
        CostCenterId = costCenterId;
        ProjectId = projectId;
    }

    /// <summary>
    /// Sets the commercial terms of the order.
    /// </summary>
    /// <param name="paymentTermsCode">The payment terms code (at most 50 characters), or <see langword="null"/>.</param>
    /// <param name="incoterms">The incoterm, or <see langword="null"/>.</param>
    /// <param name="shippingAddressJson">The shipping address as JSON.</param>
    public void SetCommercialTerms(string? paymentTermsCode, string? incoterms, string shippingAddressJson)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(shippingAddressJson);
        PaymentTermsCode = CatalogText.Optional(paymentTermsCode, PaymentTermsCodeMaxLength, nameof(paymentTermsCode));
        Incoterms = CatalogText.Optional(incoterms, SourceMaxLength, nameof(incoterms));
        ShippingAddress = shippingAddressJson;
    }

    /// <summary>
    /// Links the order to the agreement it releases and to the requisition it was raised from.
    /// </summary>
    /// <param name="supplierContractId">The agreement, or <see langword="null"/>.</param>
    /// <param name="purchaseRequisitionId">The requisition, or <see langword="null"/>.</param>
    public void LinkSources(Guid? supplierContractId, Guid? purchaseRequisitionId)
    {
        SupplierContractId = supplierContractId;
        PurchaseRequisitionId = purchaseRequisitionId;
    }

    /// <summary>
    /// Links the order to the request for quotation it was awarded from.
    /// </summary>
    /// <param name="rfqId">The request for quotation.</param>
    public void LinkRfq(Guid rfqId) => RfqId = rfqId;

    /// <summary>
    /// Makes the order the supplier order of a dropship sales order: the supplier delivers straight to the customer.
    /// </summary>
    /// <param name="salesOrderId">The sales order.</param>
    public void LinkDropship(Guid salesOrderId)
    {
        SalesOrderId = salesOrderId;
        IsDropship = true;
        SourceType = "sales_order";
        SourceId = salesOrderId.ToString();
    }

    /// <summary>
    /// Writes the order number in the purchase order number column of the procurement module.
    /// </summary>
    public void MirrorPoNumber() => PoNumber = OrderNumber;

    /// <summary>
    /// Records the moment the order was submitted for approval.
    /// </summary>
    /// <param name="at">The moment.</param>
    public void MarkSubmitted(DateTime at) => SubmittedAt = at;

    /// <summary>
    /// Moves the order to the approval queue and locks it against changes.
    /// </summary>
    /// <exception cref="BusinessRuleViolationException">The state machine does not allow the move.</exception>
    public void AwaitApproval()
    {
        ChangeStatus(PurchaseOrderStatus.PendingApproval);
        IsLocked = true;
    }

    /// <summary>
    /// Links the approval workflow instance the order waits for.
    /// </summary>
    /// <param name="instanceId">The instance.</param>
    public void AttachWorkflow(Guid instanceId) => WorkflowInstanceId = instanceId;

    /// <summary>
    /// Gives an order whose approval ended without a decision back to its author: an unlocked draft.
    /// </summary>
    /// <exception cref="BusinessRuleViolationException">The state machine does not allow the move.</exception>
    public void ReturnToDraft()
    {
        ChangeStatus(PurchaseOrderStatus.Draft);
        IsLocked = false;
        WorkflowInstanceId = null;
    }

    /// <summary>
    /// Approves the order and unlocks it.
    /// </summary>
    /// <param name="at">The moment of the approval.</param>
    /// <param name="approver">The approving user, or <see langword="null"/> when the system approved.</param>
    /// <exception cref="BusinessRuleViolationException">The state machine does not allow the move.</exception>
    public void Approve(DateTime at, Guid? approver)
    {
        ChangeStatus(PurchaseOrderStatus.Approved);
        IsLocked = false;
        ApprovedAt = at;
        ApprovedBy = approver;
    }

    /// <summary>
    /// Rejects the order and unlocks it.
    /// </summary>
    /// <exception cref="BusinessRuleViolationException">The state machine does not allow the move.</exception>
    public void Reject()
    {
        ChangeStatus(PurchaseOrderStatus.Rejected);
        IsLocked = false;
    }

    /// <summary>
    /// Marks the order as sent to the supplier.
    /// </summary>
    /// <param name="at">The moment it was sent.</param>
    /// <exception cref="BusinessRuleViolationException">The state machine does not allow the move.</exception>
    public void MarkSent(DateTime at)
    {
        ChangeStatus(PurchaseOrderStatus.Sent);
        SentAt = at;
    }

    /// <summary>
    /// Closes the order: nothing more will be received against it.
    /// </summary>
    /// <param name="at">The moment of the closing.</param>
    /// <exception cref="BusinessRuleViolationException">The state machine does not allow the move.</exception>
    public void Close(DateTime at)
    {
        ChangeStatus(PurchaseOrderStatus.Closed);
        ClosedAt = at;
    }

    /// <summary>
    /// Reopens a closed order: partially received when goods were already received, approved otherwise.
    /// </summary>
    /// <param name="goodsReceived">Whether any line has received goods.</param>
    /// <exception cref="BusinessRuleViolationException">The state machine does not allow the move.</exception>
    public void Reopen(bool goodsReceived)
    {
        ChangeStatus(goodsReceived ? PurchaseOrderStatus.PartiallyReceived : PurchaseOrderStatus.Approved);
        ClosedAt = null;
    }

    /// <summary>
    /// Remembers the channel of the latest transmission to the supplier.
    /// </summary>
    /// <param name="channel">The channel (see <see cref="PurchaseOrderDispatchChannels"/>).</param>
    public void RecordDispatch(string channel) => DispatchChannel = CatalogText.Optional(channel, SourceMaxLength, nameof(channel));

    /// <summary>
    /// Counts a reminder sent to the supplier.
    /// </summary>
    /// <param name="at">The moment of the reminder.</param>
    /// <returns>The level of the reminder (the new count).</returns>
    public int RecordReminder(DateTime at)
    {
        ReminderCount++;
        LastReminderAt = at;
        return ReminderCount;
    }

    /// <summary>Moves the delivery day after the buyer accepted the dates a supplier proposed.</summary>
    /// <param name="latest">The latest delivery day of the lines.</param>
    public void Reschedule(DateOnly latest)
    {
        PromisedDeliveryDate = latest;
        DeliveryDueDate = latest;
    }

    /// <summary>
    /// Records the confirmation of the supplier that reached the order: its number, the moment and the promised delivery
    /// day, which becomes the delivery date MRP and the reminders read.
    /// </summary>
    /// <param name="number">The number the supplier gave to the confirmation.</param>
    /// <param name="at">The moment the confirmation was applied.</param>
    /// <param name="promised">The latest delivery day promised, or <see langword="null"/>.</param>
    /// <param name="confirm">Whether the order moves to the confirmed status (false keeps the current status).</param>
    /// <exception cref="BusinessRuleViolationException">The state machine does not allow the move.</exception>
    public void ApplyConfirmation(string number, DateTime at, DateOnly? promised, bool confirm)
    {
        if (confirm)
        {
            ChangeStatus(PurchaseOrderStatus.Confirmed);
        }

        SupplierConfirmationNumber = CatalogText.Optional(number, SupplierConfirmationNumberMaxLength, nameof(number));
        ConfirmedAt = at;
        PromisedDeliveryDate = promised;
        DeliveryDueDate = promised ?? DeliveryDueDate;
    }

    /// <summary>
    /// Cancels the order, unlocks it and releases its budget commitment.
    /// </summary>
    /// <exception cref="BusinessRuleViolationException">The state machine does not allow the move.</exception>
    public void Cancel()
    {
        ChangeStatus(PurchaseOrderStatus.Cancelled);
        IsLocked = false;
        ReleaseBudget();
    }

    /// <summary>
    /// Releases the amount committed on the budget.
    /// </summary>
    public void ReleaseBudget()
    {
        IsBudgetEncumbered = false;
        BudgetCommittedAmount = 0m;
    }

    /// <summary>
    /// Determines whether the order can be edited (a draft that no approval locks).
    /// </summary>
    /// <returns><see langword="true"/> when the order is an unlocked draft.</returns>
    public bool IsEditableDraft() => string.Equals(Status, PurchaseOrderStatus.Draft, StringComparison.Ordinal) && !IsLocked;

    private static string NormalizeCurrency(string currency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        var trimmed = currency.Trim();
        return trimmed.Length == 3
            ? trimmed.ToUpperInvariant()
            : throw new ArgumentOutOfRangeException(nameof(currency), currency, "The currency must have exactly three characters.");
    }
}
