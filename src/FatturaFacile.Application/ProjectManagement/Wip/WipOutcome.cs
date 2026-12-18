// <copyright file="WipOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Wip;

/// <summary>The outcome of the valuation of one project.</summary>
/// <param name="Run">The run.</param>
/// <param name="Replayed">Whether the run existed already (nothing was booked again).</param>
public sealed record WipOutcome(PrjWipValuationRun Run, bool Replayed);
