// <copyright file="MrpSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>The input of the calculation.</summary>
/// <param name="Parameters">The settings.</param>
/// <param name="Items">The planned items.</param>
/// <param name="Demands">The demand.</param>
/// <param name="Supplies">The open receipts.</param>
/// <param name="Shutdowns">The closures.</param>
/// <param name="Calendars">The work center calendars.</param>
/// <param name="Alternatives">The alternative work centers.</param>
/// <param name="FixedBlocks">The blocks that stay where they are.</param>
public sealed record MrpSnapshot(
    RunParameters Parameters,
    IReadOnlyDictionary<Guid, ItemPlanningData> Items,
    IReadOnlyList<DemandLine> Demands,
    IReadOnlyList<SupplyLine> Supplies,
    IReadOnlyList<ShutdownRange> Shutdowns,
    IReadOnlyDictionary<Guid, WorkCenterCalendar> Calendars,
    IReadOnlyDictionary<Guid, IReadOnlyList<Guid>> Alternatives,
    IReadOnlyList<ScheduleBlockPlan> FixedBlocks);
