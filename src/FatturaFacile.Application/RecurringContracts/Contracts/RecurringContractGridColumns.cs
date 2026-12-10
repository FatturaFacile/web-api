// <copyright file="RecurringContractGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.RecurringContracts;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// The columns of the contracts grid.
/// </summary>
public static class RecurringContractGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<RecurringContract> Map { get; } = new GridColumnMap<RecurringContract>()
        .Add("id", c => c.Id)
        .Add("customer_id", c => c.CustomerId)
        .Add("contract_number", c => c.ContractNumber)
        .Add("title", c => c.Title)
        .Add("contract_type", c => c.ContractType)
        .Add("status", c => c.Status)
        .Add("start_date", c => c.StartDate)
        .Add("end_date", c => c.EndDate)
        .Add("billing_frequency", c => c.BillingFrequency)
        .Add("next_billing_date", c => c.NextBillingDate)
        .Add("currency", c => c.Currency)
        .Add("auto_renew", c => c.AutoRenew)
        .Add("created_at", c => c.CreatedAt);
}
