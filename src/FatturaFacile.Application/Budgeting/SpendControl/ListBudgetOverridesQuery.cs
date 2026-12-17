// <copyright file="ListBudgetOverridesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Lists the override requests, newest first.</summary>
/// <param name="Grid">The paging.</param>
/// <param name="Status">The status.</param>
/// <param name="Scope">The scope.</param>
/// <param name="SourceId">The document.</param>
public sealed record ListBudgetOverridesQuery(GridRequest Grid, string? Status, string? Scope, string? SourceId) : IQuery<GridResult<BudgetOverrideDto>>;
