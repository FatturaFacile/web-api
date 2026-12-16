// <copyright file="StepDownAuditDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>The audit trail of the secondary allocation.</summary>
/// <param name="Method">The algorithm.</param>
/// <param name="PrimaryCosts">The primary costs by center identifier.</param>
/// <param name="Transfers">The transfers.</param>
/// <param name="GrossServiceCosts">The total cost of the service centers.</param>
/// <param name="Unallocated">The service costs without a receiver.</param>
public sealed record StepDownAuditDto(
    string Method,
    IReadOnlyDictionary<string, CenterAmountDto> PrimaryCosts,
    IReadOnlyList<AuditTransferDto> Transfers,
    IReadOnlyList<CenterAmountDto> GrossServiceCosts,
    decimal Unallocated);
