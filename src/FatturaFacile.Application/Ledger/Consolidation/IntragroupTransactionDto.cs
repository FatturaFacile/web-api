// <copyright file="IntragroupTransactionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// An intragroup transaction as the API returns it (Laravel "ConsolidationInputResource" of an "IntragroupTransaction").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="GroupId">The group.</param>
/// <param name="RelationId">The intercompany relation, if any.</param>
/// <param name="SellerTenantId">The member that sells.</param>
/// <param name="BuyerTenantId">The member that buys.</param>
/// <param name="AssetType">The kind of asset: inventory or fixed_asset.</param>
/// <param name="Description">The description, if any.</param>
/// <param name="TransactionDate">The date, as yyyy-MM-dd.</param>
/// <param name="SalePrice">The sale price with four decimals, if known.</param>
/// <param name="SellerCost">The cost of the seller with four decimals, if known.</param>
/// <param name="MarginAmount">The margin with four decimals, if known.</param>
/// <param name="RemainingPercentage">The share still in the group, with four decimals.</param>
/// <param name="OpeningRemainingPercentage">The share in the group at the beginning of the year, with four decimals, if known.</param>
/// <param name="UsefulLifeYears">The useful life of a fixed asset, if any.</param>
/// <param name="AssetAccountId">The account of the buyer that carries the asset.</param>
/// <param name="ProfitAccountId">The account of the seller that carries the profit.</param>
/// <param name="DepreciationAccountId">The depreciation account of the buyer, if any.</param>
/// <param name="Currency">The currency of the amounts.</param>
public sealed record IntragroupTransactionDto(
    Guid Id,
    Guid GroupId,
    Guid? RelationId,
    Guid SellerTenantId,
    Guid BuyerTenantId,
    string AssetType,
    string? Description,
    string TransactionDate,
    string? SalePrice,
    string? SellerCost,
    string? MarginAmount,
    string RemainingPercentage,
    string? OpeningRemainingPercentage,
    int? UsefulLifeYears,
    Guid AssetAccountId,
    Guid ProfitAccountId,
    Guid? DepreciationAccountId,
    string Currency)
{
    /// <summary>
    /// Builds the DTO of a transaction.
    /// </summary>
    /// <param name="transaction">The transaction.</param>
    /// <returns>The DTO.</returns>
    public static IntragroupTransactionDto From(IntragroupTransaction transaction)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        return new IntragroupTransactionDto(
            transaction.Id,
            transaction.GroupId,
            transaction.RelationId,
            transaction.SellerTenantId,
            transaction.BuyerTenantId,
            transaction.AssetType,
            transaction.Description,
            LedgerDateFormat.Day(transaction.TransactionDate),
            Text(transaction.SalePrice),
            Text(transaction.SellerCost),
            Text(transaction.MarginAmount),
            ConsolidationNumbers.Text(transaction.RemainingPercentage),
            Text(transaction.OpeningRemainingPercentage),
            transaction.UsefulLifeYears,
            transaction.AssetAccountId,
            transaction.ProfitAccountId,
            transaction.DepreciationAccountId,
            transaction.Currency);
    }

    private static string? Text(decimal? value) => value is { } amount ? ConsolidationNumbers.Text(amount) : null;
}
