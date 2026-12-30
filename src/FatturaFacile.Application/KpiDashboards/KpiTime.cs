// <copyright file="KpiTime.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>An approved timesheet with the employee it belongs to.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Number">The timesheet number.</param>
/// <param name="EmployeeId">The employee.</param>
/// <param name="CompanyId">The legal entity of the employee.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="TeamId">The team of the employee.</param>
/// <param name="Date">The work day.</param>
/// <param name="Regular">The regular hours.</param>
/// <param name="Overtime">The overtime hours.</param>
/// <param name="Billable">The billable hours.</param>
/// <param name="Total">The total hours.</param>
/// <param name="HourlyCost">The hourly cost.</param>
/// <param name="LaborCost">The labour cost.</param>
public sealed record KpiTime(Guid Id, string Number, Guid EmployeeId, Guid? CompanyId, Guid? CostCenterId, Guid? TeamId, DateOnly Date, decimal Regular, decimal Overtime, decimal Billable, decimal Total, decimal HourlyCost, decimal LaborCost);
