// <copyright file="CompareBudgetVersionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Compares a version with another one.</summary>
/// <param name="VersionId">The base.</param>
/// <param name="With">The other version.</param>
/// <param name="Filter">The period and grouping.</param>
public sealed record CompareBudgetVersionsQuery(Guid VersionId, string? With, BudgetVarianceFilter Filter) : IQuery<BudgetCompareDto>;
