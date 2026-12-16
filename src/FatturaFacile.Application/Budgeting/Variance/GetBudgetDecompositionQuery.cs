// <copyright file="GetBudgetDecompositionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>The volume and price analysis of a version.</summary>
/// <param name="VersionId">The version.</param>
/// <param name="Filter">The filter.</param>
public sealed record GetBudgetDecompositionQuery(Guid VersionId, BudgetVarianceFilter Filter) : IQuery<BudgetVolumeVarianceDto>;
