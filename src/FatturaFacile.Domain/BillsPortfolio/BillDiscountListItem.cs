// <copyright file="BillDiscountListItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// One effect of a presentation list, with its terms.
/// </summary>
public sealed class BillDiscountListItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Initializes a new instance of the <see cref="BillDiscountListItem"/> class.</summary>
    /// <param name="billDiscountListId">The list.</param>
    /// <param name="portfolioEffectId">The effect.</param>
    /// <param name="dueDate">The maturity.</param>
    /// <param name="nominalAmount">The amount of the effect.</param>
    public BillDiscountListItem(Guid billDiscountListId, Guid portfolioEffectId, DateOnly dueDate, decimal nominalAmount)
    {
        BillDiscountListId = billDiscountListId;
        PortfolioEffectId = portfolioEffectId;
        DueDate = dueDate;
        NominalAmount = nominalAmount;
        Status = ListItemStatuses.Open;
    }

    private BillDiscountListItem()
    {
        Status = string.Empty;
    }

    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the list.</summary>
    public Guid BillDiscountListId { get; }

    /// <summary>Gets the effect.</summary>
    public Guid PortfolioEffectId { get; }

    /// <summary>Gets the maturity.</summary>
    public DateOnly DueDate { get; }

    /// <summary>Gets the nominal.</summary>
    public decimal NominalAmount { get; }

    /// <summary>Gets the amount drawn on the castelletto.</summary>
    public decimal ExposureAmount { get; private set; }

    /// <summary>Gets the bank days.</summary>
    public int BankDays { get; private set; }

    /// <summary>Gets the discount interest.</summary>
    public decimal InterestAmount { get; private set; }

    /// <summary>Gets the commission.</summary>
    public decimal CommissionAmount { get; private set; }

    /// <summary>Gets the net proceeds.</summary>
    public decimal NetAmount { get; private set; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; }

    /// <summary>Gets when the castelletto was released.</summary>
    public DateTime? ReleasedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Stores the terms of the effect.</summary>
    /// <param name="quote">The quote.</param>
    public void Price(EffectQuote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ExposureAmount = quote.Exposure;
        BankDays = quote.BankDays;
        InterestAmount = quote.Interest;
        CommissionAmount = quote.Commission;
        NetAmount = quote.Net;
    }

    /// <summary>Releases the castelletto of the item.</summary>
    /// <param name="status">Settled or returned.</param>
    /// <param name="at">The instant.</param>
    public void Release(string status, DateTime at)
    {
        Status = status;
        ReleasedAt = at;
    }
}
