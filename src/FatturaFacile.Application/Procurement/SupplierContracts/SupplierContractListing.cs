// <copyright file="SupplierContractListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// The columns of the contract list that the grid protocol can sort, filter and enumerate. Money columns are compared as
/// doubles because SQLite cannot order or compare decimals.
/// </summary>
public static class SupplierContractListing
{
    /// <summary>
    /// Gets the grid columns of the contract list.
    /// </summary>
    public static GridColumnMap<SupplierContract> Columns { get; } = new GridColumnMap<SupplierContract>()
        .Add("id", c => c.Id)
        .Add("supplier_id", c => c.SupplierId)
        .Add("contract_number", c => c.ContractNumber)
        .Add("title", c => c.Title)
        .Add("contract_type", c => c.ContractType)
        .Add("total_committed_amount", c => (double)c.TotalCommittedAmount)
        .Add("consumed_amount", c => (double)c.ConsumedAmount)
        .Add("currency", c => c.Currency)
        .Add("starts_at", c => c.StartsAt)
        .Add("ends_at", c => c.EndsAt)
        .Add("status", c => c.Status)
        .Add("is_locked", c => c.IsLocked)
        .Add("created_at", c => c.CreatedAt);
}
