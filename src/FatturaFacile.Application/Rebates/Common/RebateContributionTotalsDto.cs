// <copyright file="RebateContributionTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// The contributions of an agreement by status.
/// </summary>
/// <param name="Planned">The planned amount.</param>
/// <param name="Accrued">The accrued amount.</param>
/// <param name="Settled">The settled amount.</param>
public sealed record RebateContributionTotalsDto(
    decimal Planned,
    decimal Accrued,
    decimal Settled);
