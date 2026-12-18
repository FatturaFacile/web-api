// <copyright file="ReconciliationSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>The records the monthly payroll reconciliation reads.</summary>
/// <param name="Employees">The personnel records.</param>
/// <param name="Profiles">The time profiles.</param>
/// <param name="Events">The clock events.</param>
/// <param name="Leaves">The leave requests.</param>
/// <param name="LeaveTypes">The leave types.</param>
/// <param name="Closings">The monthly closings.</param>
/// <param name="Tenants">The companies.</param>
public sealed record ReconciliationSources(
    IRepository<HrEmployeeRecord> Employees,
    IRepository<TimeProfile> Profiles,
    IRepository<ClockEvent> Events,
    IRepository<LeaveRequest> Leaves,
    IRepository<LeaveType> LeaveTypes,
    IRepository<TimePeriodClosing> Closings,
    IRepository<Tenant> Tenants);
