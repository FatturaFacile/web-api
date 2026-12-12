// <copyright file="CrossDockAdrDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// The stored ADR assessment of a cross-dock order.
/// </summary>
/// <param name="HasDangerousGoods">Whether the load carries dangerous goods.</param>
/// <param name="TotalPoints">The ADR points total.</param>
/// <param name="Threshold">The exemption threshold.</param>
/// <param name="RequiresFullAdr">Whether the full ADR rules apply.</param>
/// <param name="Blocked">Whether the goods must not be loaded together.</param>
/// <param name="Violations">The incompatible pairs.</param>
/// <param name="Warnings">The warnings.</param>
/// <param name="CheckedAt">When the assessment was made.</param>
public sealed record CrossDockAdrDto(
    bool HasDangerousGoods,
    decimal TotalPoints,
    decimal Threshold,
    bool RequiresFullAdr,
    bool Blocked,
    IReadOnlyList<AdrViolation> Violations,
    IReadOnlyList<AdrWarning> Warnings,
    DateTime? CheckedAt);
