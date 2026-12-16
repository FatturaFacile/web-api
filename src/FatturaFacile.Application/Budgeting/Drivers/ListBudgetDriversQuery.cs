// <copyright file="ListBudgetDriversQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>Lists the drivers of a version by name.</summary>
/// <param name="VersionId">The version.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListBudgetDriversQuery(Guid VersionId, GridRequest Grid) : IQuery<GridResult<BudgetDriverDto>>;
