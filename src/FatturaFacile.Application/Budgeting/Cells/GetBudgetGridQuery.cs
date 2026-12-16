// <copyright file="GetBudgetGridQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Cells;

/// <summary>Reads the grid of a version.</summary>
/// <param name="VersionId">The version.</param>
public sealed record GetBudgetGridQuery(Guid VersionId) : IQuery<BudgetGridDto>;
