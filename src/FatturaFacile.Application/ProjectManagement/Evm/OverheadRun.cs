// <copyright file="OverheadRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>One run of the allocation of an overhead pool to projects.</summary>
/// <param name="RunKey">The key of the run: running it again replaces its lines.</param>
/// <param name="CostCenterId">The cost centre of the pool.</param>
/// <param name="Pool">The pool in the company currency.</param>
/// <param name="Start">The first day of the period.</param>
/// <param name="End">The last day of the period.</param>
/// <param name="Driver">The driver: labor_hours, direct_cost or custom_weights.</param>
/// <param name="CustomWeights">The weights by project, for the custom weights driver.</param>
/// <param name="ProjectIds">The projects of the run; every open project when none.</param>
public sealed record OverheadRun(
    string RunKey,
    Guid CostCenterId,
    decimal Pool,
    DateOnly Start,
    DateOnly End,
    string Driver,
    IReadOnlyDictionary<string, decimal> CustomWeights,
    IReadOnlyList<Guid> ProjectIds);
