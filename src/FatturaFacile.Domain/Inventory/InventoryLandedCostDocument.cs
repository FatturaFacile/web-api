// <copyright file="InventoryLandedCostDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A landed cost document (table "inventory_landed_cost_documents", Laravel "LandedCostDocument"): freight, duty, insurance or brokerage
/// that is spread over the cost layers of goods receipts. A reversal is a document of its own with negative amounts.
/// </summary>
/// <param name="number">The document number, "LC-YYYY-NNNNN" (a reversal adds "-R").</param>
/// <param name="costType">The cost type.</param>
/// <param name="allocationKey">The allocation key.</param>
/// <param name="currency">The currency of the amount.</param>
/// <param name="exchangeRate">The rate to the company currency.</param>
/// <param name="totalAmount">The amount in the currency of the document.</param>
/// <param name="documentDate">The date of the document.</param>
public sealed class InventoryLandedCostDocument(string number, string costType, string allocationKey, string currency, decimal exchangeRate, decimal totalAmount, DateOnly documentDate)
    : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 2000;

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the document number.</summary>
    public string Number { get; } = number;

    /// <summary>Gets the status, see <see cref="InventoryLandedCostStatuses"/>.</summary>
    public string Status { get; private set; } = InventoryLandedCostStatuses.Draft;

    /// <summary>Gets the cost type.</summary>
    public string CostType { get; } = costType;

    /// <summary>Gets the allocation key.</summary>
    public string AllocationKey { get; } = allocationKey;

    /// <summary>Gets the currency of the amount.</summary>
    public string Currency { get; } = currency;

    /// <summary>Gets the rate to the company currency.</summary>
    public decimal ExchangeRate { get; } = exchangeRate;

    /// <summary>Gets the amount in the currency of the document (negative on a reversal).</summary>
    public decimal TotalAmount { get; } = totalAmount;

    /// <summary>Gets the date of the document.</summary>
    public DateOnly DocumentDate { get; } = documentDate;

    /// <summary>Gets the supplier invoice that billed the cost, if any.</summary>
    public Guid? SupplierInvoiceId { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <summary>Gets the ledger entry of the document.</summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>Gets the revaluation the document made.</summary>
    public Guid? RevaluationId { get; private set; }

    /// <summary>Gets when the document was applied (UTC).</summary>
    public DateTime? AppliedAt { get; private set; }

    /// <summary>Gets who applied the document.</summary>
    public Guid? AppliedBy { get; private set; }

    /// <summary>Gets the document this one reverses.</summary>
    public Guid? ReversalOfId { get; private set; }

    /// <summary>Gets when the document was reversed (UTC).</summary>
    public DateTime? ReversedAt { get; private set; }

    /// <summary>Gets who reversed the document.</summary>
    public Guid? ReversedBy { get; private set; }

    /// <summary>Gets why the document was reversed.</summary>
    public string? ReversalReason { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Sets the optional values of a new document.
    /// </summary>
    /// <param name="supplierInvoiceId">The supplier invoice.</param>
    /// <param name="notes">The notes.</param>
    public void Describe(Guid? supplierInvoiceId, string? notes)
    {
        SupplierInvoiceId = supplierInvoiceId;
        Notes = notes;
    }

    /// <summary>
    /// Marks the document as applied.
    /// </summary>
    /// <param name="at">When it was applied (UTC).</param>
    /// <param name="userId">Who applied it.</param>
    /// <param name="journalEntryId">The ledger entry, if one was booked.</param>
    /// <param name="revaluationId">The revaluation.</param>
    public void MarkApplied(DateTime at, Guid? userId, Guid? journalEntryId, Guid? revaluationId)
    {
        Status = InventoryLandedCostStatuses.Applied;
        AppliedAt = at;
        AppliedBy = userId;
        JournalEntryId = journalEntryId;
        RevaluationId = revaluationId;
    }

    /// <summary>
    /// Makes the document the reversal of another one: it is born applied.
    /// </summary>
    /// <param name="originalId">The document it reverses.</param>
    /// <param name="at">When it was applied (UTC).</param>
    /// <param name="userId">Who reversed the original.</param>
    public void ReverseOf(Guid originalId, DateTime at, Guid? userId)
    {
        ReversalOfId = originalId;
        Status = InventoryLandedCostStatuses.Applied;
        AppliedAt = at;
        AppliedBy = userId;
    }

    /// <summary>
    /// Links the ledger entry and the revaluation of a reversal.
    /// </summary>
    /// <param name="journalEntryId">The ledger entry, if one was booked.</param>
    /// <param name="revaluationId">The revaluation.</param>
    public void Link(Guid? journalEntryId, Guid? revaluationId)
    {
        JournalEntryId = journalEntryId;
        RevaluationId = revaluationId;
    }

    /// <summary>
    /// Marks the document as reversed.
    /// </summary>
    /// <param name="at">When it was reversed (UTC).</param>
    /// <param name="userId">Who reversed it.</param>
    /// <param name="reason">Why.</param>
    public void MarkReversed(DateTime at, Guid? userId, string reason)
    {
        Status = InventoryLandedCostStatuses.Reversed;
        ReversedAt = at;
        ReversedBy = userId;
        ReversalReason = reason;
    }
}
