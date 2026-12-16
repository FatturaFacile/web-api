// <copyright file="BudgetDashboardVersionsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Dashboard;

/// <summary>The versions of the company counted.</summary>
/// <param name="Total">All of them.</param>
/// <param name="ByStatus">Per status.</param>
/// <param name="ByType">Per type.</param>
public sealed record BudgetDashboardVersionsDto(int Total, IReadOnlyDictionary<string, int> ByStatus, IReadOnlyDictionary<string, int> ByType);
