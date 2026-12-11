// <copyright file="RevenueContractDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The IFRS 15 revenue contract of a subscription, with its obligations and slices when asked.
/// </summary>
/// <param name="Id">The contract.</param>
/// <param name="TenantId">The company.</param>
/// <param name="ContractNumber">The number.</param>
/// <param name="SubscriptionId">The subscription.</param>
/// <param name="TotalTransactionPrice">The transaction price.</param>
/// <param name="Currency">The currency.</param>
/// <param name="InceptionDate">The first day of the subscription.</param>
/// <param name="TerminationDate">The last day of the committed term.</param>
/// <param name="Status">The status.</param>
/// <param name="PerformanceObligations">The obligations, or <see langword="null"/> in the list.</param>
/// <param name="CreatedAt">When the contract was created.</param>
public sealed record RevenueContractDto(
    Guid Id,
    Guid? TenantId,
    string ContractNumber,
    Guid SubscriptionId,
    decimal TotalTransactionPrice,
    string Currency,
    DateOnly InceptionDate,
    DateOnly? TerminationDate,
    string Status,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<PerformanceObligationDto>? PerformanceObligations,
    DateTime? CreatedAt)
{
    /// <summary>Presents a contract.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="obligations">The obligations, or <see langword="null"/> to leave them out.</param>
    /// <returns>The DTO.</returns>
    public static RevenueContractDto From(RevenueContract contract, IReadOnlyList<PerformanceObligationDto>? obligations)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return new RevenueContractDto(contract.Id, contract.TenantId, contract.ContractNumber, contract.SubscriptionId, contract.TotalTransactionPrice, contract.Currency, contract.InceptionDate, contract.TerminationDate, contract.Status, obligations, contract.CreatedAt);
    }
}
