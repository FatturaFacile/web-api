// <copyright file="ListBudgetImportsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>Lists the imports of a version, latest first.</summary>
/// <param name="VersionId">The version.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListBudgetImportsQuery(Guid VersionId, GridRequest Grid) : IQuery<GridResult<BudgetImportDto>>;
