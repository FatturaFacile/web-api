// <copyright file="GetWorkCenterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Reads a work center.</summary>
/// <param name="Id">The work center.</param>
public sealed record GetWorkCenterQuery(Guid Id) : IQuery<WorkCenterDto>;
