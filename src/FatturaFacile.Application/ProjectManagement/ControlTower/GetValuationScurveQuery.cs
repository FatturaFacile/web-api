// <copyright file="GetValuationScurveQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>Reads the earned value S-curve of a project: one point per valuation, oldest first.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record GetValuationScurveQuery(Guid ProjectId) : IQuery<IReadOnlyList<ValuationPointDto>>;
