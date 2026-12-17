// <copyright file="GetBomCostAllocationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Reads the cost allocation of a revision.</summary>
/// <param name="Id">The revision.</param>
public sealed record GetBomCostAllocationQuery(Guid Id) : IQuery<BomCostAllocationDto>;
