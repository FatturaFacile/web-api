// <copyright file="ForecastingDemandSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The rows of a demand forecast test.</summary>
/// <param name="Product">The product.</param>
/// <param name="Warehouse">The warehouse.</param>
public sealed record ForecastingDemandSeed(Guid Product, Guid Warehouse);
