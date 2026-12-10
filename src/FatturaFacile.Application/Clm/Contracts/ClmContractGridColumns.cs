// <copyright file="ClmContractGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Clm;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// The columns of the contract grid.
/// </summary>
public static class ClmContractGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<ClmContractAgreement> Map { get; } = new GridColumnMap<ClmContractAgreement>()
        .Add("id", c => c.Id)
        .Add("contract_number", c => c.ContractNumber)
        .Add("title", c => c.Title)
        .Add("counterparty_type", c => c.CounterpartyType)
        .Add("counterparty_name", c => c.CounterpartyName)
        .Add("category", c => c.Category)
        .Add("effective_date", c => c.EffectiveDate)
        .Add("initial_end_date", c => c.InitialEndDate)
        .Add("renewal_type", c => c.RenewalType)
        .Add("last_valid_cancellation_date", c => c.LastValidCancellationDate)
        .Add("total_contract_value", c => c.TotalContractValue)
        .Add("currency", c => c.Currency)
        .Add("indexation_rule", c => c.IndexationRule)
        .Add("status", c => c.Status)
        .Add("governing_law", c => c.GoverningLaw)
        .Add("created_at", c => c.CreatedAt);
}
