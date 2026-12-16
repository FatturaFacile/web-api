// <copyright file="ListIndustrialCostCentersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.CostCenters;

/// <summary>Lists the centers in waterfall order.</summary>
public sealed record ListIndustrialCostCentersQuery : IQuery<IReadOnlyList<IndustrialCostCenterDto>>;
