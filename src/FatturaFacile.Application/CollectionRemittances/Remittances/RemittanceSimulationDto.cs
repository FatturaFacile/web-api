// <copyright file="RemittanceSimulationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>The simulation of a remittance.</summary>
/// <param name="AccountingMode">The accounting mode.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Items">The number of receivables.</param>
/// <param name="TotalAmount">Their total.</param>
/// <param name="AdvancePercentage">The advance percentage.</param>
/// <param name="AdvanceAmount">The advance.</param>
/// <param name="AccruedInterestEstimate">The estimated interest.</param>
/// <param name="CommissionAmount">The commission.</param>
/// <param name="CreditLine">The impact on the credit line.</param>
/// <param name="Errors">What the receivables miss, by installment.</param>
/// <param name="Valid">Whether the remittance can be created.</param>
public sealed record RemittanceSimulationDto(
    string AccountingMode,
    string Currency,
    int Items,
    decimal TotalAmount,
    decimal AdvancePercentage,
    decimal AdvanceAmount,
    decimal AccruedInterestEstimate,
    decimal CommissionAmount,
    CreditLineImpactDto? CreditLine,
    IReadOnlyDictionary<string, IReadOnlyList<string>> Errors,
    bool Valid);
