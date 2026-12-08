// <copyright file="LandedCost.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// A landed cost document of the procurement module (table "procurement_landed_costs"): freight, duty, insurance or another
/// cost of purchased goods that is allocated to the lines of goods receipts. The amount is in the accounting currency.
/// </summary>
public sealed class LandedCost
    : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="LandedCost"/> class.
    /// </summary>
    /// <param name="number">The number of the document.</param>
    /// <param name="costType">The kind of cost.</param>
    /// <param name="allocationMethod">The method that splits the amount on the receipt lines.</param>
    /// <param name="amount">The amount (two decimals).</param>
    /// <param name="currency">The currency code.</param>
    /// <param name="costDate">The date of the cost.</param>
    public LandedCost(string number, string costType, string allocationMethod, decimal amount, string currency, DateOnly costDate)
    {
        LandedCostNumber = CatalogText.Required(number, 255, nameof(number));
        CostType = CatalogText.Required(costType, 255, nameof(costType));
        AllocationMethod = CatalogText.Required(allocationMethod, 255, nameof(allocationMethod));
        Amount = amount;
        Currency = CatalogText.Required(currency, 255, nameof(currency)).ToUpperInvariant();
        CostDate = costDate;
    }

    private LandedCost()
    {
        LandedCostNumber = string.Empty;
        CostType = string.Empty;
        AllocationMethod = string.Empty;
        Currency = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the number of the document.
    /// </summary>
    public string LandedCostNumber { get; }

    /// <summary>
    /// Gets the kind of cost.
    /// </summary>
    public string CostType { get; }

    /// <summary>
    /// Gets the method that splits the amount on the receipt lines.
    /// </summary>
    public string AllocationMethod { get; }

    /// <summary>
    /// Gets the status (see <see cref="LandedCostStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = LandedCostStatuses.Draft;

    /// <summary>
    /// Gets the amount to allocate.
    /// </summary>
    public decimal Amount { get; }

    /// <summary>
    /// Gets the currency code.
    /// </summary>
    public string Currency { get; }

    /// <summary>
    /// Gets the supplier invoice that carries the cost.
    /// </summary>
    public Guid? PassiveInvoiceId { get; private set; }

    /// <summary>
    /// Gets the supplier that charged the cost.
    /// </summary>
    public Guid? SupplierId { get; private set; }

    /// <summary>
    /// Gets the date of the cost.
    /// </summary>
    public DateOnly CostDate { get; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the moment the document was posted.
    /// </summary>
    public DateTime? PostedAt { get; private set; }

    /// <summary>
    /// Gets the journal entry of the posting, or <see langword="null"/> while the document is not posted.
    /// </summary>
    public Guid? JournalEntryId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Stores the optional references and the description.
    /// </summary>
    /// <param name="passiveInvoiceId">The supplier invoice, or <see langword="null"/>.</param>
    /// <param name="supplierId">The supplier, or <see langword="null"/>.</param>
    /// <param name="description">The description, or <see langword="null"/>.</param>
    public void Describe(Guid? passiveInvoiceId, Guid? supplierId, string? description)
    {
        PassiveInvoiceId = passiveInvoiceId;
        SupplierId = supplierId;
        Description = CatalogText.Optional(description, DescriptionMaxLength, nameof(description));
    }

    /// <summary>
    /// Marks the document as posted.
    /// </summary>
    /// <param name="postedAt">The moment of the posting.</param>
    public void Post(DateTime postedAt)
    {
        Status = LandedCostStatuses.Posted;
        PostedAt = postedAt;
    }

    /// <summary>
    /// Links the journal entry that booked the posting.
    /// </summary>
    /// <param name="journalEntryId">The entry, or <see langword="null"/> when nothing was booked.</param>
    public void LinkJournalEntry(Guid? journalEntryId) => JournalEntryId = journalEntryId;

    /// <summary>
    /// Marks the document as cancelled.
    /// </summary>
    public void Cancel() => Status = LandedCostStatuses.Cancelled;
}
