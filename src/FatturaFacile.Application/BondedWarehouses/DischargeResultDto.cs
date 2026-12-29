// <copyright file="DischargeResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// The plan of a discharge with its customs summary.
/// </summary>
/// <param name="Simulated">Whether nothing was written.</param>
/// <param name="Lines">The parts.</param>
/// <param name="Summary">The totals.</param>
/// <param name="MovementIds">The recorded movements.</param>
public sealed record DischargeResultDto(
    bool Simulated,
    IReadOnlyList<DischargeLineDto> Lines,
    DischargeSummaryDto Summary,
    IReadOnlyList<Guid> MovementIds);
