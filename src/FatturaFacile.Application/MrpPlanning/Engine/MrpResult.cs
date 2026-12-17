// <copyright file="MrpResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>The output of the calculation.</summary>
/// <param name="Proposals">The proposals.</param>
/// <param name="Blocks">The new blocks.</param>
/// <param name="MaxLowLevelCode">The deepest level.</param>
public sealed record MrpResult(
    IReadOnlyList<PlannedProposal> Proposals,
    IReadOnlyList<ScheduleBlockPlan> Blocks,
    int MaxLowLevelCode);
