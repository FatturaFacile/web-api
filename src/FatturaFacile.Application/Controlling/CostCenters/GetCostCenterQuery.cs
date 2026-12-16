// <copyright file="GetCostCenterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>Gets one cost center.</summary>
/// <param name="Id">The cost center.</param>
public sealed record GetCostCenterQuery(Guid Id) : IQuery<CostCenterDto>;
