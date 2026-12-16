// <copyright file="BudgetActualVolumeFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Actuals;

/// <summary>The query string of the actual volumes.</summary>
/// <param name="AccountId">account_id.</param>
/// <param name="CostCenterId">cost_center_id.</param>
/// <param name="ProjectId">project_id.</param>
/// <param name="Month">month, "yyyy-MM".</param>
public sealed record BudgetActualVolumeFilter(string? AccountId, string? CostCenterId, string? ProjectId, string? Month);
