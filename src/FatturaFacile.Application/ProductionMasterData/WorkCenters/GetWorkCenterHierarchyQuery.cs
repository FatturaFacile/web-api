// <copyright file="GetWorkCenterHierarchyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Reads a work center and its descendants as a tree.</summary>
/// <param name="Id">The work center.</param>
public sealed record GetWorkCenterHierarchyQuery(Guid Id) : IQuery<WorkCenterNodeDto>;
