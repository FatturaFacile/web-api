// <copyright file="SupplierContractDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// A supplier contract as the API returns it (Laravel "SupplierContractResource"; the amounts are numbers).
/// </summary>
/// <param name="Id">The contract.</param>
/// <param name="ContractNumber">The contract number.</param>
/// <param name="Title">The title.</param>
/// <param name="ContractType">The contract type.</param>
/// <param name="TotalCommittedAmount">The ceiling of the agreement.</param>
/// <param name="ConsumedAmount">The consumed amount.</param>
/// <param name="MinimumSpendAmount">The guaranteed minimum spend.</param>
/// <param name="AlertThresholdPercent">The percentage of the ceiling from which the balance warns.</param>
/// <param name="Currency">The currency.</param>
/// <param name="StartsAt">The first day.</param>
/// <param name="EndsAt">The last day.</param>
/// <param name="Status">The status.</param>
/// <param name="IsLocked">Whether a workflow locked the contract.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="CreatedAt">The moment the contract was registered.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel resource field by field.")]
public sealed record SupplierContractDto(
    Guid Id,
    string ContractNumber,
    string Title,
    string ContractType,
    decimal TotalCommittedAmount,
    decimal ConsumedAmount,
    decimal? MinimumSpendAmount,
    decimal AlertThresholdPercent,
    string Currency,
    DateOnly StartsAt,
    DateOnly EndsAt,
    string Status,
    bool IsLocked,
    Guid SupplierId,
    DateTime? CreatedAt);
