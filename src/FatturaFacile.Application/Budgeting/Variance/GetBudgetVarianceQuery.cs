// <copyright file="GetBudgetVarianceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Budget versus actual of a version.</summary>
/// <param name="VersionId">The version.</param>
/// <param name="Filter">The filter.</param>
public sealed record GetBudgetVarianceQuery(Guid VersionId, BudgetVarianceFilter Filter) : IQuery<BudgetVarianceDto>;
