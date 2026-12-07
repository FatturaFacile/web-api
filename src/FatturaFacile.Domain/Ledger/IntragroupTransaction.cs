// <copyright file="IntragroupTransaction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A sale of inventory or of a fixed asset between two members of a consolidation group (Laravel "IntragroupTransaction", table
/// "gl_intragroup_transactions"): the profit of the seller that is still in the group is eliminated by the consolidation.
/// </summary>
/// <param name="groupId">The group.</param>
/// <param name="sellerTenantId">The member that sells.</param>
/// <param name="buyerTenantId">The member that buys, another member than the seller.</param>
/// <param name="assetType">The kind of asset, see <see cref="ConsolidationVocabulary.AssetTypes"/>.</param>
/// <param name="transactionDate">The date of the sale.</param>
/// <param name="assetAccountId">The account of the buyer that carries the asset.</param>
/// <param name="profitAccountId">The account of the seller that carries the profit.</param>
public sealed class IntragroupTransaction(Guid groupId, Guid sellerTenantId, Guid buyerTenantId, string assetType, DateOnly transactionDate, Guid assetAccountId, Guid profitAccountId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 255;

    /// <summary>
    /// The number of decimals of the amounts and percentages.
    /// </summary>
    public const int Decimals = 4;

    /// <summary>
    /// The longest useful life, in years.
    /// </summary>
    public const int MaxUsefulLifeYears = 100;

    /// <summary>
    /// The currency of a transaction that has none.
    /// </summary>
    public const string DefaultCurrency = "EUR";

    /// <summary>
    /// Gets the tenant that owns the group.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the group.
    /// </summary>
    public Guid GroupId { get; } = groupId;

    /// <summary>
    /// Gets the intercompany relation of the two members, if any.
    /// </summary>
    public Guid? RelationId { get; private set; }

    /// <summary>
    /// Gets the member that sells.
    /// </summary>
    public Guid SellerTenantId { get; } = sellerTenantId;

    /// <summary>
    /// Gets the member that buys.
    /// </summary>
    public Guid BuyerTenantId { get; } = buyerTenantId != sellerTenantId
        ? buyerTenantId
        : throw new ArgumentException("A transaction is made with another company.", nameof(buyerTenantId));

    /// <summary>
    /// Gets the kind of asset.
    /// </summary>
    public string AssetType { get; } = ConsolidationVocabulary.Require(ConsolidationVocabulary.AssetTypes, assetType, nameof(assetType));

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the date of the sale.
    /// </summary>
    public DateOnly TransactionDate { get; } = transactionDate;

    /// <summary>
    /// Gets the sale price, if known.
    /// </summary>
    public decimal? SalePrice { get; private set; }

    /// <summary>
    /// Gets the cost of the seller, if known.
    /// </summary>
    public decimal? SellerCost { get; private set; }

    /// <summary>
    /// Gets the margin of the seller: stated, or the sale price less the cost.
    /// </summary>
    public decimal? MarginAmount { get; private set; }

    /// <summary>
    /// Gets the share of the asset that is still in the group at the end of the year, in percent.
    /// </summary>
    public decimal RemainingPercentage { get; private set; } = 100m;

    /// <summary>
    /// Gets the share of the asset that was in the group at the beginning of the year, in percent, if known.
    /// </summary>
    public decimal? OpeningRemainingPercentage { get; private set; }

    /// <summary>
    /// Gets the useful life of a fixed asset, in years.
    /// </summary>
    public int? UsefulLifeYears { get; private set; }

    /// <summary>
    /// Gets the account of the buyer that carries the asset.
    /// </summary>
    public Guid AssetAccountId { get; } = assetAccountId;

    /// <summary>
    /// Gets the account of the seller that carries the profit.
    /// </summary>
    public Guid ProfitAccountId { get; } = profitAccountId;

    /// <summary>
    /// Gets the depreciation account of the buyer, if any.
    /// </summary>
    public Guid? DepreciationAccountId { get; private set; }

    /// <summary>
    /// Gets the currency of the amounts.
    /// </summary>
    public string Currency { get; private set; } = DefaultCurrency;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the terms of the transaction.
    /// </summary>
    /// <param name="relationId">The intercompany relation, if any.</param>
    /// <param name="description">The description, if any.</param>
    /// <param name="currency">The ISO 4217 code, or <see langword="null"/> for the default.</param>
    /// <param name="salePrice">The sale price, if known.</param>
    /// <param name="sellerCost">The cost of the seller, if known.</param>
    /// <param name="marginAmount">The margin, if stated; otherwise the sale price less the cost when both are known.</param>
    /// <exception cref="ArgumentException">The currency is not three letters.</exception>
    public void Describe(Guid? relationId, string? description, string? currency, decimal? salePrice, decimal? sellerCost, decimal? marginAmount)
    {
        RelationId = relationId;
        Description = CatalogText.Optional(description, DescriptionMaxLength, nameof(description));
        var code = CatalogText.Optional(currency, ConsolidationGroup.CurrencyLength, nameof(currency))?.ToUpperInvariant() ?? DefaultCurrency;
        Currency = code.Length == ConsolidationGroup.CurrencyLength && code.All(char.IsAsciiLetterUpper)
            ? code
            : throw new ArgumentException("A currency code has three letters.", nameof(currency));
        SalePrice = salePrice;
        SellerCost = sellerCost;
        MarginAmount = marginAmount ?? (salePrice is { } price && sellerCost is { } cost ? price - cost : null);
    }

    /// <summary>
    /// Sets how much of the asset is still in the group, and the useful life and depreciation account of a fixed asset.
    /// </summary>
    /// <param name="remainingPercentage">The share still in the group at the end of the year, from 0 to 100 percent, or <see langword="null"/> for 100.</param>
    /// <param name="openingRemainingPercentage">The share at the beginning of the year, from 0 to 100 percent, if known.</param>
    /// <param name="usefulLifeYears">The useful life from 1 to 100 years, if any.</param>
    /// <param name="depreciationAccountId">The depreciation account of the buyer, if any.</param>
    /// <exception cref="ArgumentOutOfRangeException">A percentage or the life is out of range.</exception>
    public void Track(decimal? remainingPercentage, decimal? openingRemainingPercentage, int? usefulLifeYears, Guid? depreciationAccountId)
    {
        RemainingPercentage = remainingPercentage is null or (>= 0 and <= 100)
            ? remainingPercentage ?? 100m
            : throw new ArgumentOutOfRangeException(nameof(remainingPercentage), remainingPercentage, "The share is 0 to 100 percent.");
        OpeningRemainingPercentage = openingRemainingPercentage is null or (>= 0 and <= 100)
            ? openingRemainingPercentage
            : throw new ArgumentOutOfRangeException(nameof(openingRemainingPercentage), openingRemainingPercentage, "The share is 0 to 100 percent.");
        UsefulLifeYears = usefulLifeYears is null or (>= 1 and <= MaxUsefulLifeYears)
            ? usefulLifeYears
            : throw new ArgumentOutOfRangeException(nameof(usefulLifeYears), usefulLifeYears, "The life is 1 to 100 years.");
        DepreciationAccountId = depreciationAccountId;
    }
}
