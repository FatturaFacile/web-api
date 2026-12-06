// <copyright file="SupplierContractPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Maps the supplier contracts to the response contract.
/// </summary>
public static class SupplierContractPresenter
{
    /// <summary>
    /// Maps a contract.
    /// </summary>
    /// <param name="contract">The contract.</param>
    /// <returns>The response record.</returns>
    public static SupplierContractDto Map(SupplierContract contract)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return new SupplierContractDto(
            contract.Id,
            contract.ContractNumber,
            contract.Title,
            contract.ContractType,
            contract.TotalCommittedAmount,
            contract.ConsumedAmount,
            contract.MinimumSpendAmount,
            contract.AlertThresholdPercent,
            contract.Currency,
            contract.StartsAt,
            contract.EndsAt,
            contract.Status,
            contract.IsLocked,
            contract.SupplierId,
            contract.CreatedAt);
    }
}
