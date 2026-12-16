// <copyright file="DerivationDimensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Derivation;

/// <summary>The analytical dimensions of a posting line: the ones the user chose, the ones a rule derives or the ones the engine resolved.</summary>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProfitCenterId">The profit center.</param>
/// <param name="ProjectId">The project or job order.</param>
/// <param name="ProductLineId">The product line.</param>
/// <param name="CostElementType">The cost element type.</param>
public sealed record DerivationDimensions(
    Guid? CostCenterId = null,
    Guid? ProfitCenterId = null,
    Guid? ProjectId = null,
    Guid? ProductLineId = null,
    string? CostElementType = null);
