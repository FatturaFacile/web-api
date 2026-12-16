// <copyright file="CartonPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The automatic cartonization of what is left to pack.
/// </summary>
/// <param name="Parcels">The proposed parcels.</param>
/// <param name="Unpackable">The items that fit no carton.</param>
/// <param name="MissingDimensions">The SKUs without dimensions, whose volume is not counted.</param>
/// <param name="Summary">The totals.</param>
public sealed record CartonPlanDto(
    IReadOnlyList<CartonProposalDto> Parcels,
    IReadOnlyList<UnpackableItemDto> Unpackable,
    IReadOnlyList<string> MissingDimensions,
    CartonPlanSummaryDto Summary);
