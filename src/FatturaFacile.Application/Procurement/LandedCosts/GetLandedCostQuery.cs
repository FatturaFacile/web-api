// <copyright file="GetLandedCostQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Gets a landed cost with its allocations.
/// </summary>
/// <param name="Id">The landed cost.</param>
public sealed record GetLandedCostQuery(Guid Id) : IQuery<LandedCostDto>;
