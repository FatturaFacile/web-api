// <copyright file="RatioInputs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// The figures the financial ratios are made of, in the accounting currency: the result of the fiscal year and the balance sheet at
/// its last day.
/// </summary>
/// <param name="Revenue">The revenue of the year.</param>
/// <param name="CostOfGoodsSold">The cost of goods sold of the year.</param>
/// <param name="NetIncome">The net income of the year.</param>
/// <param name="Cash">The balance of the cash accounts.</param>
/// <param name="Receivables">The balance of the receivable accounts.</param>
/// <param name="Inventory">The balance of the inventory accounts.</param>
/// <param name="OtherCurrentAssets">The balance of the other current asset accounts.</param>
/// <param name="CurrentLiabilities">The balance of the current liability accounts, on the credit side.</param>
/// <param name="NonCurrentLiabilities">The balance of the non-current liability accounts, on the credit side.</param>
/// <param name="Equity">The equity, with the result that is not closed yet.</param>
/// <param name="TotalAssets">The balance of the asset and work in progress accounts.</param>
/// <param name="Days">The number of days of the fiscal year.</param>
public sealed record RatioInputs(
    decimal Revenue,
    decimal CostOfGoodsSold,
    decimal NetIncome,
    decimal Cash,
    decimal Receivables,
    decimal Inventory,
    decimal OtherCurrentAssets,
    decimal CurrentLiabilities,
    decimal NonCurrentLiabilities,
    decimal Equity,
    decimal TotalAssets,
    int Days);
