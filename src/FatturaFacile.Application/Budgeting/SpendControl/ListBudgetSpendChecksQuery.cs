// <copyright file="ListBudgetSpendChecksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Lists the controls that ended in a warning, block or override.</summary>
/// <param name="Grid">The paging.</param>
/// <param name="Outcome">The outcome.</param>
/// <param name="SourceType">The document type.</param>
/// <param name="SourceId">The document.</param>
/// <param name="CostCenterId">The cost center.</param>
public sealed record ListBudgetSpendChecksQuery(GridRequest Grid, string? Outcome, string? SourceType, string? SourceId, string? CostCenterId)
    : IQuery<GridResult<BudgetSpendCheckDto>>;
