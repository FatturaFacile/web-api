// <copyright file="RevenueContractGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Revenue;

/// <summary>
/// The columns of the revenue contracts grid.
/// </summary>
public static class RevenueContractGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<RevenueContract> Map { get; } = new GridColumnMap<RevenueContract>()
        .Add("id", c => c.Id)
        .Add("contract_number", c => c.ContractNumber)
        .Add("subscription_id", c => c.SubscriptionId)
        .Add("total_transaction_price", c => c.TotalTransactionPrice)
        .Add("currency", c => c.Currency)
        .Add("inception_date", c => c.InceptionDate)
        .Add("termination_date", c => c.TerminationDate)
        .Add("status", c => c.Status)
        .Add("created_at", c => c.CreatedAt);
}
