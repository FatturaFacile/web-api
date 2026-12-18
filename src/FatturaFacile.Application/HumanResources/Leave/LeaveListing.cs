// <copyright file="LeaveListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>The grid columns of the leave lists.</summary>
public static class LeaveListing
{
    /// <summary>Gets the leave type columns.</summary>
    public static GridColumnMap<LeaveType> Types { get; } = new GridColumnMap<LeaveType>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("name", x => x.Name)
        .Add("category", x => x.Category)
        .Add("is_active", x => x.IsActive);

    /// <summary>Gets the accrual policy columns.</summary>
    public static GridColumnMap<LeaveAccrualPolicy> Policies { get; } = new GridColumnMap<LeaveAccrualPolicy>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("name", x => x.Name)
        .Add("leave_type_id", x => x.LeaveTypeId)
        .Add("employment_type", x => x.EmploymentType)
        .Add("valid_from", x => x.ValidFrom)
        .Add("is_active", x => x.IsActive);

    /// <summary>Gets the balance columns.</summary>
    public static GridColumnMap<LeaveBalance> Balances { get; } = new GridColumnMap<LeaveBalance>()
        .Add("id", x => x.Id)
        .Add("employee_id", x => x.EmployeeId)
        .Add("leave_type_id", x => x.LeaveTypeId)
        .Add("fiscal_year", x => x.FiscalYear);

    /// <summary>Gets the request columns.</summary>
    public static GridColumnMap<LeaveRequest> Requests { get; } = new GridColumnMap<LeaveRequest>()
        .Add("id", x => x.Id)
        .Add("request_number", x => x.RequestNumber)
        .Add("employee_id", x => x.EmployeeId)
        .Add("leave_type_id", x => x.LeaveTypeId)
        .Add("start_date", x => x.StartDate)
        .Add("end_date", x => x.EndDate)
        .Add("status", x => x.Status)
        .Add("created_at", x => x.CreatedAt);
}
