// <copyright file="PalletPlanSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// The totals of a plan.
/// </summary>
/// <param name="Groups">The destinations.</param>
/// <param name="Pallets">The pallets.</param>
/// <param name="Parcels">The parcels.</param>
/// <param name="Orders">The orders.</param>
/// <param name="Unplaced">The parcels left out.</param>
public sealed record PalletPlanSummaryDto(int Groups, int Pallets, int Parcels, int Orders, int Unplaced);
