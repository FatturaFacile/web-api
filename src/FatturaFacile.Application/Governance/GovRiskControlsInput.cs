// <copyright file="GovRiskControlsInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The controls that mitigate a risk; the list replaces the current links.</summary>
/// <param name="ControlIds">The controls.</param>
public sealed record GovRiskControlsInput(IReadOnlyList<Guid>? ControlIds);
