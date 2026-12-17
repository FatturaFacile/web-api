// <copyright file="BaselineLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Baselines;

/// <summary>A link as frozen by a baseline.</summary>
/// <param name="PredecessorNodeId">The predecessor.</param>
/// <param name="SuccessorNodeId">The successor.</param>
/// <param name="DependencyType">The type.</param>
/// <param name="LagDays">The lag.</param>
public sealed record BaselineLink(Guid PredecessorNodeId, Guid SuccessorNodeId, string DependencyType, int LagDays);
