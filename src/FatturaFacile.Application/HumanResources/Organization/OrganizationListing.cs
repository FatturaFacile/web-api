// <copyright file="OrganizationListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>The grid columns of the organisation lists.</summary>
public static class OrganizationListing
{
    /// <summary>Gets the department columns.</summary>
    public static GridColumnMap<Department> Departments { get; } = new GridColumnMap<Department>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("name", x => x.Name)
        .Add("parent_id", x => x.ParentId)
        .Add("manager_employee_id", x => x.ManagerEmployeeId)
        .Add("is_active", x => x.IsActive);

    /// <summary>Gets the position columns.</summary>
    public static GridColumnMap<Position> Positions { get; } = new GridColumnMap<Position>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("title", x => x.Title)
        .Add("department_id", x => x.DepartmentId)
        .Add("headcount_budget", x => x.HeadcountBudget)
        .Add("is_critical_role", x => x.IsCriticalRole)
        .Add("is_active", x => x.IsActive);
}
