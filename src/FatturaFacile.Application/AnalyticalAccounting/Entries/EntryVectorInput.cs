// <copyright file="EntryVectorInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>
/// One allocation vector of a posting line: where a share of the line goes, by percentage or by exact amount. A dimension that was
/// sent (even as null) replaces the one of the line; a dimension that was not sent keeps it.
/// </summary>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProfitCenterId">The profit center.</param>
/// <param name="ProjectId">The project.</param>
/// <param name="ProductLineId">The product line.</param>
/// <param name="CostElementType">The cost element type.</param>
/// <param name="Percentage">The percentage of the line, above 0 and up to 100.</param>
/// <param name="Amount">The exact amount.</param>
public sealed record EntryVectorInput(
    Optional<Guid?> CostCenterId,
    Optional<Guid?> ProfitCenterId,
    Optional<Guid?> ProjectId,
    Optional<Guid?> ProductLineId,
    Optional<string?> CostElementType,
    decimal? Percentage,
    decimal? Amount);
