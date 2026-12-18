// <copyright file="WipBatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Wip;

/// <summary>The outcome of a valuation of every open project.</summary>
/// <param name="Runs">The projects valued.</param>
/// <param name="Skipped">The projects that could not be valued.</param>
public sealed record WipBatch(IReadOnlyList<WipOutcome> Runs, IReadOnlyList<WipSkipped> Skipped);
