// <copyright file="CenterDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Derivation;

/// <summary>The master defaults of a cost center: what a posting on it gets for the dimensions nobody gave.</summary>
/// <param name="ProfitCenterId">The default profit center.</param>
/// <param name="ProjectId">The default project.</param>
/// <param name="ProductLineId">The default product line.</param>
/// <param name="CostElementType">The default cost element type.</param>
public sealed record CenterDefaults(Guid? ProfitCenterId, Guid? ProjectId, Guid? ProductLineId, string? CostElementType);
