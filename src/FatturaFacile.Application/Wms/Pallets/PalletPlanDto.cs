// <copyright file="PalletPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// A consolidation plan.
/// </summary>
/// <param name="Spec">The pallet limits.</param>
/// <param name="GroupBy">"postal_code" or "address".</param>
/// <param name="Groups">The destinations.</param>
/// <param name="Summary">The totals.</param>
public sealed record PalletPlanDto(PalletSpec Spec, string GroupBy, IReadOnlyList<PalletPlanGroupDto> Groups, PalletPlanSummaryDto Summary);
