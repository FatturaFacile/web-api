// <copyright file="BudgetLineKey.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>The account, cost center and project a line is budgeted on.</summary>
/// <param name="AccountId">The account.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProjectId">The project.</param>
public sealed record BudgetLineKey(Guid AccountId, Guid? CostCenterId, Guid? ProjectId);
