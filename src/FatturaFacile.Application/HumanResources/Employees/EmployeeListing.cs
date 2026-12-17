// <copyright file="EmployeeListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>The grid columns of the employee list.</summary>
public static class EmployeeListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<Employee> Columns { get; } = new GridColumnMap<Employee>()
        .Add("id", x => x.Id)
        .Add("employee_number", x => x.EmployeeNumber)
        .Add("first_name", x => x.FirstName)
        .Add("last_name", x => x.LastName)
        .Add("full_name", x => x.FullName)
        .Add("work_email", x => x.WorkEmail)
        .Add("department_id", x => x.DepartmentId)
        .Add("position_id", x => x.PositionId)
        .Add("employment_status", x => x.EmploymentStatus)
        .Add("employment_type", x => x.EmploymentType)
        .Add("hire_date", x => x.HireDate)
        .Add("created_at", x => x.CreatedAt);
}
