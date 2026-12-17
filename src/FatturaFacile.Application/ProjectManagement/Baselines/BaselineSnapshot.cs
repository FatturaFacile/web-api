// <copyright file="BaselineSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Baselines;

/// <summary>The stored content of a baseline.</summary>
/// <param name="Project">The totals.</param>
/// <param name="Nodes">The nodes.</param>
/// <param name="Dependencies">The links.</param>
public sealed record BaselineSnapshot(BaselineProject Project, IReadOnlyList<BaselineNode> Nodes, IReadOnlyList<BaselineLink> Dependencies);
