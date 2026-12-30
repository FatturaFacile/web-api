// <copyright file="AeoReconciliationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Result of an AEO reconciliation.
/// </summary>
/// <param name="Audits">The audit entries written.</param>
/// <param name="Critical">The critical findings.</param>
/// <param name="Minor">The minor variances.</param>
/// <param name="Matched">The matched entries.</param>
/// <param name="CguUtilizationPercent">The share of the guarantee in use.</param>
public sealed record AeoReconciliationDto(
    IReadOnlyList<AeoAuditDto> Audits,
    int Critical,
    int Minor,
    int Matched,
    decimal CguUtilizationPercent);
