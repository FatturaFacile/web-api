// <copyright file="RebatePromotion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// A trade promotion: a percentage or fixed discount valid in a date range, optionally for one product, one customer and a minimum quantity,
/// table "rebate_promotions" (Laravel "RebatePromotion").
/// </summary>
public sealed class RebatePromotion : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest code.</summary>
    public const int CodeMaxLength = 40;

    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 160;

    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="RebatePromotion"/> class, switched on.
    /// </summary>
    /// <param name="code">The code, unique in the company.</param>
    /// <param name="name">The name.</param>
    /// <param name="terms">The discount, the scope and the dates.</param>
    public RebatePromotion(string code, string name, RebatePromotionTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        Code = CatalogText.Required(code, CodeMaxLength, nameof(code));
        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
        DiscountType = RebateDiscountTypes.Percentage;
        IsActive = true;
        Redefine(terms);
    }

    /// <summary>Initializes a new instance of the <see cref="RebatePromotion"/> class for the persistence layer.</summary>
    private RebatePromotion()
    {
        Code = string.Empty;
        Name = string.Empty;
        DiscountType = RebateDiscountTypes.Percentage;
        IsActive = true;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the code.</summary>
    public string Code { get; private set; }

    /// <summary>Gets the name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the discount type, see <see cref="RebateDiscountTypes"/>.</summary>
    public string DiscountType { get; private set; }

    /// <summary>Gets the discount: a percentage or an amount.</summary>
    public decimal DiscountValue { get; private set; }

    /// <summary>Gets the product the promotion is limited to.</summary>
    public Guid? ProductId { get; private set; }

    /// <summary>Gets the customer the promotion is limited to.</summary>
    public Guid? ContactId { get; private set; }

    /// <summary>Gets the minimum quantity the promotion applies from.</summary>
    public decimal? MinQuantity { get; private set; }

    /// <summary>Gets the first day.</summary>
    public DateOnly StartsOn { get; private set; }

    /// <summary>Gets the last day.</summary>
    public DateOnly EndsOn { get; private set; }

    /// <summary>Gets a value indicating whether the promotion is switched on.</summary>
    public bool IsActive { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Replaces the discount, the scope and the dates.</summary>
    /// <param name="terms">The terms.</param>
    /// <exception cref="ArgumentOutOfRangeException">The discount type is unknown.</exception>
    public void Redefine(RebatePromotionTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        DiscountType = RebateDiscountTypes.All.Contains(terms.DiscountType, StringComparer.Ordinal) ? terms.DiscountType : throw new ArgumentOutOfRangeException(nameof(terms), terms.DiscountType, "Unknown discount type.");
        DiscountValue = terms.DiscountValue;
        ProductId = terms.ProductId;
        ContactId = terms.ContactId;
        MinQuantity = terms.MinQuantity;
        StartsOn = terms.StartsOn;
        EndsOn = terms.EndsOn;
        Notes = CatalogText.Optional(terms.Notes, NotesMaxLength, nameof(terms));
    }

    /// <summary>Changes the code.</summary>
    /// <param name="code">The code.</param>
    public void Recode(string code) => Code = CatalogText.Required(code, CodeMaxLength, nameof(code));

    /// <summary>Changes the name.</summary>
    /// <param name="name">The name.</param>
    public void Rename(string name) => Name = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>Switches the promotion on or off.</summary>
    /// <param name="active">Whether the promotion is switched on.</param>
    public void SetActive(bool active) => IsActive = active;

    /// <summary>Gets the state of the promotion on a day.</summary>
    /// <param name="day">The day.</param>
    /// <returns>One of <see cref="RebatePromotionStates"/>.</returns>
    public string StateOn(DateOnly day) => !IsActive ? RebatePromotionStates.Inactive : Dated(day);

    private string Dated(DateOnly day) => day switch
    {
        _ when day < StartsOn => RebatePromotionStates.Scheduled,
        _ when day > EndsOn => RebatePromotionStates.Expired,
        _ => RebatePromotionStates.Active,
    };
}
