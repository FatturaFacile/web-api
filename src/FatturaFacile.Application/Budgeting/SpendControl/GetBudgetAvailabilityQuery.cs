// <copyright file="GetBudgetAvailabilityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Available budget of a scope on a date.</summary>
/// <param name="Date">The date (default today).</param>
/// <param name="AccountId">The account.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProjectId">The project.</param>
public sealed record GetBudgetAvailabilityQuery(string? Date, string? AccountId, string? CostCenterId, string? ProjectId) : IQuery<BudgetAvailabilityDto>;
