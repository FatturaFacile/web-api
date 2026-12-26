// <copyright file="KpiBudgetMonth.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Budgeted revenue of a month.</summary>
/// <param name="Month">The month.</param>
/// <param name="CompanyId">The company id.</param>
/// <param name="CostCenterId">The cost center id.</param>
/// <param name="Amount">The amount.</param>
public sealed record KpiBudgetMonth(DateOnly Month, Guid? CompanyId, Guid? CostCenterId, decimal Amount);
