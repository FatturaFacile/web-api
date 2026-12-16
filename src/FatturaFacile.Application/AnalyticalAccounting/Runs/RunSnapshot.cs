// <copyright file="RunSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>A run with the trace of its steps and allocations.</summary>
/// <param name="Run">The run.</param>
/// <param name="Steps">The steps.</param>
/// <param name="Allocations">The allocations.</param>
public sealed record RunSnapshot(ApportionmentRun Run, IReadOnlyList<ApportionmentRunStep> Steps, IReadOnlyList<ApportionmentRunAllocation> Allocations);
