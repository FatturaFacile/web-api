// <copyright file="CartonPlanSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The totals of a cartonization proposal.
/// </summary>
/// <param name="ParcelCount">The number of parcels.</param>
/// <param name="GrossWeightKg">The weight of all the parcels.</param>
/// <param name="UnpackableCount">The number of units that fit no carton.</param>
public sealed record CartonPlanSummaryDto(int ParcelCount, decimal GrossWeightKg, int UnpackableCount);
