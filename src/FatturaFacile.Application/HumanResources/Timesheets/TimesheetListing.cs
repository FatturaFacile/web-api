// <copyright file="TimesheetListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Timesheets;

/// <summary>The grid columns of the timesheet list.</summary>
public static class TimesheetListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<Timesheet> Columns { get; } = new GridColumnMap<Timesheet>()
        .Add("id", x => x.Id)
        .Add("timesheet_number", x => x.TimesheetNumber)
        .Add("employee_id", x => x.EmployeeId)
        .Add("project_id", x => x.ProjectId)
        .Add("work_date", x => x.WorkDate)
        .Add("regular_hours", x => x.RegularHours)
        .Add("overtime_hours", x => x.OvertimeHours)
        .Add("total_hours", x => x.TotalHours)
        .Add("billable_hours", x => x.BillableHours)
        .Add("total_labor_cost", x => x.TotalLaborCost)
        .Add("status", x => x.Status)
        .Add("created_at", x => x.CreatedAt);
}
