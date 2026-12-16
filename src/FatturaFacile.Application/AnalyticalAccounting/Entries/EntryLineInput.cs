// <copyright file="EntryLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>A line of a manual analytical adjustment (Laravel "EntryRequest" "lines.*").</summary>
/// <param name="Amount">The signed amount.</param>
/// <param name="CostElementType">The cost element type; derived when it is not sent.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProfitCenterId">The profit center.</param>
/// <param name="ProjectId">The project.</param>
/// <param name="ProductLineId">The product line.</param>
/// <param name="AccountId">The account, a criterion of the derivation rules.</param>
/// <param name="AccountingCauseId">The accounting cause, a criterion of the derivation rules.</param>
/// <param name="ProductId">The product, a criterion of the derivation rules.</param>
/// <param name="ProductCategoryId">The product category, a criterion of the derivation rules.</param>
/// <param name="Description">The description (up to 255 characters).</param>
/// <param name="Vectors">The allocation vectors that split the line, or null for a plain line.</param>
public sealed record EntryLineInput(
    decimal? Amount,
    string? CostElementType,
    Guid? CostCenterId,
    Guid? ProfitCenterId,
    Guid? ProjectId,
    Guid? ProductLineId,
    Guid? AccountId,
    Guid? AccountingCauseId,
    Guid? ProductId,
    Guid? ProductCategoryId,
    string? Description,
    IReadOnlyList<EntryVectorInput>? Vectors);
