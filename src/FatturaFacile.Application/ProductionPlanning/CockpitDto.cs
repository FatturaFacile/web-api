// <copyright file="CockpitDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Kpis;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>The plant manager cockpit.</summary>
/// <param name="Orders">The orders.</param>
/// <param name="Machines">The machines.</param>
/// <param name="Oee">The work centers.</param>
/// <param name="Bottlenecks">The loaded work centers.</param>
/// <param name="MrpExceptions">The shortages.</param>
/// <param name="Wip">The work in progress.</param>
/// <param name="Kpis">The KPIs.</param>
public sealed record CockpitDto(
    CockpitOrdersDto Orders,
    MachineStatesDto Machines,
    IReadOnlyList<KpiWorkCenterDto> Oee,
    IReadOnlyList<CockpitBottleneckDto> Bottlenecks,
    CockpitMrpDto MrpExceptions,
    CockpitWipDto Wip,
    CockpitKpisDto Kpis);
