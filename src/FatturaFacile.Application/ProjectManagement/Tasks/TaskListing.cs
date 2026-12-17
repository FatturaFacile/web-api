// <copyright file="TaskListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>The grid columns of the tasks.</summary>
public static class TaskListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<PrjTask> Columns { get; } = new GridColumnMap<PrjTask>()
        .Add("id", x => x.Id)
        .Add("task_number", x => x.TaskNumber)
        .Add("wbs_code", x => x.WbsCode)
        .Add("title", x => x.Title)
        .Add("status", x => x.Status)
        .Add("priority", x => x.Priority)
        .Add("sort_order", x => x.SortOrder)
        .Add("planned_start_date", x => x.PlannedStartDate)
        .Add("planned_end_date", x => x.PlannedEndDate);
}
