// <copyright file="SalesOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A customer sales order (table "sales_orders"). The number comes from the gapless series of the tenant, the totals are
/// computed from the lines, and the status follows <see cref="SalesOrderStatus.Machine"/>.
/// </summary>
/// <param name="contactId">The customer contact.</param>
/// <param name="orderNumber">The number taken from the order series.</param>
/// <param name="date">The document date.</param>
/// <param name="currency">The ISO 4217 currency code (three characters).</param>
public sealed class SalesOrder(Guid contactId, string orderNumber, DateOnly date, string currency) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The code of an invalid status change.
    /// </summary>
    public const string InvalidStatusTransitionCode = "invalid_sales_order_status_transition";

    /// <summary>
    /// The maximum length of the order number, the payment terms and the shipping method.
    /// </summary>
    public const int ShortTextMaxLength = 255;

    /// <summary>
    /// The maximum length of the incoterm place.
    /// </summary>
    public const int IncotermPlaceMaxLength = 100;

    /// <summary>
    /// The maximum length of the notes a request may send (the stored notes also keep the cancellation reasons).
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// The credit status of an order whose credit check was not performed yet.
    /// </summary>
    public const string CreditPendingCheck = "pending_check";

    /// <summary>
    /// The credit status of an order confirmed while the credit check of the company is off.
    /// </summary>
    public const string CreditNotChecked = "not_checked";

    /// <summary>
    /// The inventory status of an order whose stock reservations were given back.
    /// </summary>
    public const string InventoryReleased = "released";

    /// <summary>
    /// The billing status of an order with nothing invoiced.
    /// </summary>
    public const string BillingUnbilled = "unbilled";

    /// <summary>
    /// The billing status of an order with part of its lines invoiced.
    /// </summary>
    public const string BillingPartiallyBilled = "partially_billed";

    /// <summary>
    /// The billing status of an order with every line invoiced.
    /// </summary>
    public const string BillingBilled = "billed";

    /// <summary>
    /// The fulfillment status of an order with nothing delivered.
    /// </summary>
    public const string FulfillmentUnfulfilled = "unfulfilled";

    /// <summary>
    /// The fulfillment status of an order with part of its lines delivered.
    /// </summary>
    public const string FulfillmentPartial = "partial";

    /// <summary>
    /// The fulfillment status of an order with every line delivered.
    /// </summary>
    public const string FulfillmentFulfilled = "fulfilled";

    /// <summary>
    /// The type of an ordinary order.
    /// </summary>
    public const string OrderTypeStandard = "standard";

    /// <summary>
    /// The type of an order released against a blanket agreement.
    /// </summary>
    public const string OrderTypeCallOff = "call_off";

    /// <summary>
    /// The order type of a sales order the supplier of a purchase order ships straight to the customer (dropshipment).
    /// </summary>
    public const string OrderTypeDropship = "dropship";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the type of the order (see <see cref="OrderTypeStandard"/> and <see cref="OrderTypeCallOff"/>).
    /// </summary>
    public string OrderType { get; private set; } = OrderTypeStandard;

    /// <summary>
    /// Gets the blanket agreement a call-off order was released against.
    /// </summary>
    public Guid? BlanketAgreementId { get; private set; }

    /// <summary>
    /// Gets the warehouse the order ships from (stored as stated; no stock is moved here).
    /// </summary>
    public Guid? WarehouseId { get; private set; }

    /// <summary>
    /// Gets the delivery date requested by the customer.
    /// </summary>
    public DateOnly? RequestedDeliveryDate { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the order is a call-off of a blanket agreement.
    /// </summary>
    public bool IsCallOff => string.Equals(OrderType, OrderTypeCallOff, StringComparison.Ordinal) && BlanketAgreementId is not null;

    /// <summary>
    /// Gets the customer contact.
    /// </summary>
    public Guid ContactId { get; private set; } = contactId;

    /// <summary>
    /// Gets the quote the order was created from.
    /// </summary>
    public Guid? QuoteId { get; private set; }

    /// <summary>
    /// Gets the number taken from the order series.
    /// </summary>
    public string OrderNumber { get; } = CatalogText.Required(orderNumber, ShortTextMaxLength, nameof(orderNumber));

    /// <summary>
    /// Gets the document date.
    /// </summary>
    public DateOnly Date { get; private set; } = date;

    /// <summary>
    /// Gets the due date, when any.
    /// </summary>
    public DateOnly? DueDate { get; private set; }

    /// <summary>
    /// Gets the ISO 4217 currency code.
    /// </summary>
    public string Currency { get; private set; } = NormalizeCurrency(currency);

    /// <summary>
    /// Gets the total of the lines before discounts and taxes.
    /// </summary>
    public decimal Subtotal { get; private set; }

    /// <summary>
    /// Gets the total line discount.
    /// </summary>
    public decimal DiscountAmount { get; private set; }

    /// <summary>
    /// Gets the net total after discounts.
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
    /// Gets the workflow status (see <see cref="SalesOrderStatus"/>).
    /// </summary>
    public string Status { get; private set; } = SalesOrderStatus.Draft;

    /// <summary>
    /// Gets the notes shown on the document; a cancellation appends its reason.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the discount policy applied to the order.
    /// </summary>
    public Guid? DiscountPolicyId { get; private set; }

    /// <summary>
    /// Gets the price list the order was priced with.
    /// </summary>
    public Guid? PriceListId { get; private set; }

    /// <summary>
    /// Gets the customer agreement of the order (owned by the agreements module, not ported yet).
    /// </summary>
    public Guid? CustomerAgreementId { get; }

    /// <summary>
    /// Gets the sales representative (owned by the commissions module, not ported yet).
    /// </summary>
    public Guid? SalesRepId { get; }

    /// <summary>
    /// Gets the approval workflow instance (owned by the approval flow, not ported yet).
    /// </summary>
    public Guid? WorkflowInstanceId { get; }

    /// <summary>
    /// Gets the credit check outcome of the order.
    /// </summary>
    public string CreditStatus { get; private set; } = CreditPendingCheck;

    /// <summary>
    /// Gets the reason of a credit hold, when any (the credit module is not ported yet).
    /// </summary>
    public string? CreditHoldReason { get; private set; }

    /// <summary>
    /// Gets the stock reservation status of the order.
    /// </summary>
    public string InventoryStatus { get; private set; } = "pending";

    /// <summary>
    /// Gets the delivery progress of the order.
    /// </summary>
    public string FulfillmentStatus { get; private set; } = FulfillmentUnfulfilled;

    /// <summary>
    /// Gets the invoicing progress of the order.
    /// </summary>
    public string BillingStatus { get; private set; } = BillingUnbilled;

    /// <summary>
    /// Gets the payment terms.
    /// </summary>
    public string? PaymentTerms { get; private set; }

    /// <summary>
    /// Gets the shipping method.
    /// </summary>
    public string? ShippingMethod { get; private set; }

    /// <summary>
    /// Gets the shipping address.
    /// </summary>
    public string? ShippingAddress { get; }

    /// <summary>
    /// Gets the billing address.
    /// </summary>
    public string? BillingAddress { get; }

    /// <summary>
    /// Gets the time the order was confirmed.
    /// </summary>
    public DateTime? ConfirmedAt { get; private set; }

    /// <summary>
    /// Gets the user who approved the order.
    /// </summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>
    /// Gets the approval time.
    /// </summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>
    /// Gets the Incoterm of the order.
    /// </summary>
    public string? Incoterm { get; private set; }

    /// <summary>
    /// Gets the place the Incoterm refers to.
    /// </summary>
    public string? IncotermPlace { get; private set; }

    /// <summary>
    /// Gets the moment the invoicing of the order was authorized by the delivery of a dropshipment.
    /// </summary>
    public DateTime? BillingAuthorizedAt { get; private set; }

    /// <summary>
    /// Gets the reference of the authorization to invoice the order.
    /// </summary>
    public string? BillingAuthorizationReference { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Changes the customer.
    /// </summary>
    /// <param name="contactId">The customer contact.</param>
    public void ChangeContact(Guid contactId) => ContactId = contactId;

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
    /// Sets the due date.
    /// </summary>
    /// <param name="dueDate">The date, or <see langword="null"/>.</param>
    public void SetDueDate(DateOnly? dueDate) => DueDate = dueDate;

    /// <summary>
    /// Sets the notes.
    /// </summary>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetNotes(string? notes) => Notes = CatalogText.Optional(notes, int.MaxValue, nameof(notes));

    /// <summary>
    /// Links the order to the quote it was created from.
    /// </summary>
    /// <param name="quoteId">The quote.</param>
    public void LinkQuote(Guid quoteId) => QuoteId = quoteId;

    /// <summary>
    /// Makes the order a call-off released against a blanket agreement.
    /// </summary>
    /// <param name="blanketAgreementId">The agreement.</param>
    /// <param name="warehouseId">The warehouse stated by the release, or <see langword="null"/>.</param>
    /// <param name="requestedDeliveryDate">The requested delivery date, or <see langword="null"/>.</param>
    public void MarkCallOff(Guid blanketAgreementId, Guid? warehouseId, DateOnly? requestedDeliveryDate)
    {
        OrderType = OrderTypeCallOff;
        BlanketAgreementId = blanketAgreementId;
        WarehouseId = warehouseId;
        RequestedDeliveryDate = requestedDeliveryDate;
    }

    /// <summary>
    /// Makes the order a dropship order: a supplier ships the goods straight to the customer.
    /// </summary>
    public void MarkDropship() => OrderType = OrderTypeDropship;

    /// <summary>
    /// Authorizes the invoicing of the order for what a dropshipment delivered.
    /// </summary>
    /// <param name="authorizedAt">The moment of the authorization.</param>
    /// <param name="reference">The reference of the authorization.</param>
    public void AuthorizeBilling(DateTime authorizedAt, string reference)
    {
        BillingAuthorizedAt = authorizedAt;
        BillingAuthorizationReference = reference;
    }

    /// <summary>
    /// Sets the Incoterm of the order.
    /// </summary>
    /// <param name="incoterm">The code, or <see langword="null"/>.</param>
    /// <param name="place">The place, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The code is not an Incoterm.</exception>
    public void SetIncoterm(string? incoterm, string? place)
    {
        if (incoterm is not null && !Incoterms.IsValid(incoterm))
        {
            throw new ArgumentOutOfRangeException(nameof(incoterm), incoterm, "The Incoterm is not valid.");
        }

        Incoterm = incoterm;
        IncotermPlace = CatalogText.Optional(place, IncotermPlaceMaxLength, nameof(place));
    }

    /// <summary>
    /// Sets the commercial references of the order.
    /// </summary>
    /// <param name="priceListId">The price list, or <see langword="null"/>.</param>
    /// <param name="discountPolicyId">The discount policy, or <see langword="null"/>.</param>
    /// <param name="paymentTerms">The payment terms, or <see langword="null"/>.</param>
    /// <param name="shippingMethod">The shipping method, or <see langword="null"/>.</param>
    public void SetCommercialTerms(Guid? priceListId, Guid? discountPolicyId, string? paymentTerms, string? shippingMethod)
    {
        PriceListId = priceListId;
        DiscountPolicyId = discountPolicyId;
        PaymentTerms = CatalogText.Optional(paymentTerms, ShortTextMaxLength, nameof(paymentTerms));
        ShippingMethod = CatalogText.Optional(shippingMethod, ShortTextMaxLength, nameof(shippingMethod));
    }

    /// <summary>
    /// Stores the totals computed from the lines.
    /// </summary>
    /// <param name="subtotal">The total before discounts and taxes.</param>
    /// <param name="discountAmount">The total discount.</param>
    /// <param name="totalNet">The net total.</param>
    /// <param name="totalTax">The total VAT.</param>
    /// <param name="totalGross">The grand total.</param>
    public void SetTotals(decimal subtotal, decimal discountAmount, decimal totalNet, decimal totalTax, decimal totalGross)
    {
        Subtotal = subtotal;
        DiscountAmount = discountAmount;
        TotalNet = totalNet;
        TotalTax = totalTax;
        TotalGross = totalGross;
    }

    /// <summary>
    /// Moves the order to another status; staying in the same status is allowed.
    /// </summary>
    /// <param name="status">The target status.</param>
    /// <exception cref="BusinessRuleViolationException">The state machine does not allow the move.</exception>
    public void ChangeStatus(string status)
    {
        ArgumentNullException.ThrowIfNull(status);
        if (!SalesOrderStatus.Machine.Allows(Status, status))
        {
            throw new BusinessRuleViolationException(
                InvalidStatusTransitionCode,
                $"A sales order cannot move from {Status} to {status}.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = Status, ["to"] = status });
        }

        Status = status;
    }

    /// <summary>
    /// Confirms the order with the verdict of the credit check (not checked when the check is off).
    /// </summary>
    /// <param name="at">The confirmation time (kept when the order was confirmed before).</param>
    /// <param name="creditStatus">The credit status to record.</param>
    /// <param name="creditReason">The reason of a warning, or <see langword="null"/>.</param>
    /// <exception cref="BusinessRuleViolationException">The order cannot be confirmed from its status.</exception>
    public void Confirm(DateTime at, string creditStatus = CreditNotChecked, string? creditReason = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(creditStatus);
        ChangeStatus(SalesOrderStatus.Confirmed);
        ConfirmedAt ??= at;
        CreditStatus = creditStatus;
        CreditHoldReason = creditReason;
    }

    /// <summary>
    /// Approves the order internally and records who approved it and when.
    /// </summary>
    /// <param name="approvedBy">The approving user, or <see langword="null"/> when unknown.</param>
    /// <param name="at">The approval time.</param>
    /// <exception cref="BusinessRuleViolationException">The order cannot be approved from its status.</exception>
    public void Approve(Guid? approvedBy, DateTime at)
    {
        ChangeStatus(SalesOrderStatus.Approved);
        ApprovedBy = approvedBy;
        ApprovedAt = at;
    }

    /// <summary>
    /// Puts the order on credit hold: the credit check did not approve it.
    /// </summary>
    /// <param name="reason">Why the credit check refused the order.</param>
    /// <exception cref="BusinessRuleViolationException">The order cannot be put on hold from its status.</exception>
    public void PlaceOnCreditHold(string reason)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        ChangeStatus(SalesOrderStatus.OnHold);
        CreditStatus = CreditStatuses.OrderOnHold;
        CreditHoldReason = reason;
    }

    /// <summary>
    /// Releases the order after its last credit hold was released: an order on hold becomes confirmed.
    /// </summary>
    /// <param name="at">The release time.</param>
    /// <exception cref="BusinessRuleViolationException">The order cannot be confirmed from its status.</exception>
    public void ReleaseCreditHold(DateTime at)
    {
        if (string.Equals(Status, SalesOrderStatus.OnHold, StringComparison.Ordinal))
        {
            ChangeStatus(SalesOrderStatus.Confirmed);
            ConfirmedAt ??= at;
        }

        CreditStatus = CreditStatuses.OrderApproved;
        CreditHoldReason = null;
    }

    /// <summary>
    /// Records the verdict of a credit check on the order.
    /// </summary>
    /// <param name="creditStatus">The credit status.</param>
    /// <param name="creditReason">The reason, or <see langword="null"/>.</param>
    public void RecordCreditCheck(string creditStatus, string? creditReason)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(creditStatus);
        CreditStatus = creditStatus;
        CreditHoldReason = creditReason;
    }

    /// <summary>
    /// Cancels the order, gives its stock reservations back and keeps the reason in the notes.
    /// </summary>
    /// <param name="reason">The reason of the cancellation.</param>
    /// <exception cref="BusinessRuleViolationException">The order cannot be cancelled from its status.</exception>
    public void Cancel(string reason)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        ChangeStatus(SalesOrderStatus.Cancelled);
        InventoryStatus = InventoryReleased;
        Notes = $"{Notes}\nCancellation reason: {reason}".Trim();
    }

    /// <summary>
    /// Records a delivery from the delivered quantities of the lines: delivered lines ship the order, a partial delivery
    /// puts it in fulfillment.
    /// </summary>
    /// <param name="lines">The lines of the order, with the quantities delivered so far.</param>
    /// <exception cref="BusinessRuleViolationException">The order cannot move to shipped or in fulfillment from its status.</exception>
    public void RecordDelivery(IReadOnlyCollection<SalesOrderItem> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var allFulfilled = lines.All(line => line.QuantityDelivered >= line.Quantity);
        ChangeStatus(allFulfilled ? SalesOrderStatus.Shipped : SalesOrderStatus.InFulfillment);
        FulfillmentStatus = allFulfilled ? FulfillmentFulfilled : FulfillmentOf(lines);
    }

    /// <summary>
    /// Records that a delivery was taken back (a draft delivery note was deleted): the fulfillment status follows the
    /// remaining delivered quantities and the workflow status stays.
    /// </summary>
    /// <param name="lines">The lines of the order, with the quantities delivered after the take-back.</param>
    public void RecordDeliveryReverted(IReadOnlyCollection<SalesOrderItem> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        FulfillmentStatus = FulfillmentOf(lines);
    }

    /// <summary>
    /// Records the invoiced quantities of the lines: every line invoiced bills the order, some invoiced makes it partially
    /// billed. The workflow status stays.
    /// </summary>
    /// <param name="lines">The lines of the order, with the quantities invoiced so far.</param>
    public void RecordBilling(IReadOnlyCollection<SalesOrderItem> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        if (lines.Count > 0 && lines.All(line => line.QuantityInvoiced >= line.Quantity))
        {
            BillingStatus = BillingBilled;
            return;
        }

        BillingStatus = lines.Any(line => line.QuantityInvoiced > 0) ? BillingPartiallyBilled : BillingUnbilled;
    }

    /// <summary>
    /// Sets the billing status of an order billed by a billing plan (its items are shares of the net total, not quantities).
    /// </summary>
    /// <param name="fullyBilled"><see langword="true"/> when every item of the plan is invoiced, <see langword="false"/> when some are pending.</param>
    public void RecordPlanBilling(bool fullyBilled) =>
        BillingStatus = fullyBilled ? BillingBilled : BillingPartiallyBilled;

    private static string FulfillmentOf(IReadOnlyCollection<SalesOrderItem> lines) =>
        lines.Any(line => line.QuantityDelivered > 0) ? FulfillmentPartial : FulfillmentUnfulfilled;

    private static string NormalizeCurrency(string currency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        var trimmed = currency.Trim();
        return trimmed.Length == 3
            ? trimmed
            : throw new ArgumentOutOfRangeException(nameof(currency), currency, "The currency must have exactly three characters.");
    }
}
