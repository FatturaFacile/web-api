// <copyright file="ListBudgetCommitmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Lists the commitments.</summary>
/// <param name="Grid">The paging.</param>
/// <param name="Status">The status.</param>
/// <param name="SourceType">The document type.</param>
/// <param name="FiscalYear">The fiscal year.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProjectId">The project.</param>
public sealed record ListBudgetCommitmentsQuery(GridRequest Grid, string? Status, string? SourceType, string? FiscalYear, string? CostCenterId, string? ProjectId)
    : IQuery<GridResult<BudgetCommitmentDto>>;
