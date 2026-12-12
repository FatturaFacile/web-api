// <copyright file="InventoryRevaluation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A revaluation of the stock (table "inventory_revaluations", Laravel "InventoryRevaluation"): what a landed cost document moved
/// between the stock on hand, the cost of goods sold and the purchase price variance.
/// </summary>
/// <param name="sourceType">What caused it, "landed_cost".</param>
/// <param name="sourceId">The document that caused it.</param>
/// <param name="postingDate">The date of the ledger entry.</param>
/// <param name="totalInventoryDelta">The change of the stock value.</param>
/// <param name="totalCogsDelta">The change of the cost of goods sold.</param>
/// <param name="totalVarianceDelta">The change of the purchase price variance.</param>
public sealed class InventoryRevaluation(string sourceType, Guid sourceId, DateOnly postingDate, decimal totalInventoryDelta, decimal totalCogsDelta, decimal totalVarianceDelta)
    : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The source type of a landed cost document.</summary>
    public const string LandedCostSource = "landed_cost";

    /// <summary>The source type of the revaluation that follows a change of the valuation method of an item; the source is the item.</summary>
    public const string MethodChangeSource = "method_change";

    /// <summary>The status of a revaluation that is on the books.</summary>
    public const string Posted = "posted";

    /// <summary>The status of a revaluation that a reversal undid.</summary>
    public const string Reversed = "reversed";

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets what caused the revaluation.</summary>
    public string SourceType { get; } = sourceType;

    /// <summary>Gets the document that caused it.</summary>
    public Guid SourceId { get; } = sourceId;

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; } = Posted;

    /// <summary>Gets the date of the ledger entry.</summary>
    public DateOnly PostingDate { get; } = postingDate;

    /// <summary>Gets the change of the stock value.</summary>
    public decimal TotalInventoryDelta { get; } = totalInventoryDelta;

    /// <summary>Gets the change of the cost of goods sold.</summary>
    public decimal TotalCogsDelta { get; } = totalCogsDelta;

    /// <summary>Gets the change of the purchase price variance.</summary>
    public decimal TotalVarianceDelta { get; } = totalVarianceDelta;

    /// <summary>Gets the ledger entry.</summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>Gets the revaluation this one reverses.</summary>
    public Guid? ReversalOfId { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Links the ledger entry.
    /// </summary>
    /// <param name="journalEntryId">The entry, if one was booked.</param>
    public void LinkJournal(Guid? journalEntryId) => JournalEntryId = journalEntryId;

    /// <summary>
    /// Makes the revaluation the reversal of another one.
    /// </summary>
    /// <param name="originalId">The revaluation it reverses.</param>
    public void ReverseOf(Guid originalId) => ReversalOfId = originalId;

    /// <summary>
    /// Marks the revaluation as undone by a reversal.
    /// </summary>
    public void MarkReversed() => Status = Reversed;
}
