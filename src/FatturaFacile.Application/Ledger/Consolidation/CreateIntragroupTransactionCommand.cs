// <copyright file="CreateIntragroupTransactionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Records a sale of inventory or of a fixed asset between two members of a group
/// (Laravel "ConsolidationInputController@storeTransaction").
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record CreateIntragroupTransactionCommand(Guid GroupId) : ICommand<IntragroupTransactionDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the intercompany relation of the two members, which must belong to the group.
    /// </summary>
    public Guid? RelationId { get; init; }

    /// <summary>
    /// Gets the member that sells.
    /// </summary>
    public Guid? SellerTenantId { get; init; }

    /// <summary>
    /// Gets the member that buys (another member than the seller).
    /// </summary>
    public Guid? BuyerTenantId { get; init; }

    /// <summary>
    /// Gets the kind of asset: inventory or fixed_asset.
    /// </summary>
    public string? AssetType { get; init; }

    /// <summary>
    /// Gets the description, at most 255 characters.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the date of the sale.
    /// </summary>
    public DateOnly? TransactionDate { get; init; }

    /// <summary>
    /// Gets the currency, three capital letters (trimmed and capitalised before the validation).
    /// </summary>
    public string? Currency { get; init; }

    /// <summary>
    /// Gets the sale price with at most four decimals.
    /// </summary>
    public decimal? SalePrice { get; init; }

    /// <summary>
    /// Gets the cost of the seller with at most four decimals.
    /// </summary>
    public decimal? SellerCost { get; init; }

    /// <summary>
    /// Gets the margin with at most four decimals.
    /// </summary>
    public decimal? MarginAmount { get; init; }

    /// <summary>
    /// Gets the share still in the group, from 0 to 100 percent with at most four decimals.
    /// </summary>
    public decimal? RemainingPercentage { get; init; }

    /// <summary>
    /// Gets the share in the group at the beginning of the year, from 0 to 100 percent with at most four decimals.
    /// </summary>
    public decimal? OpeningRemainingPercentage { get; init; }

    /// <summary>
    /// Gets the useful life of a fixed asset, from 1 to 100 years.
    /// </summary>
    public int? UsefulLifeYears { get; init; }

    /// <summary>
    /// Gets the account of the buyer that carries the asset.
    /// </summary>
    public Guid? AssetAccountId { get; init; }

    /// <summary>
    /// Gets the account of the seller that carries the profit.
    /// </summary>
    public Guid? ProfitAccountId { get; init; }

    /// <summary>
    /// Gets the depreciation account of the buyer.
    /// </summary>
    public Guid? DepreciationAccountId { get; init; }
}
