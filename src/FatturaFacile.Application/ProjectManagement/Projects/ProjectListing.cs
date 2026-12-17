// <copyright file="ProjectListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>The grid columns of the projects.</summary>
public static class ProjectListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<PrjProject> Columns { get; } = new GridColumnMap<PrjProject>()
        .Add("id", x => x.Id)
        .Add("project_number", x => x.ProjectNumber)
        .Add("name", x => x.Name)
        .Add("status", x => x.Status)
        .Add("project_type", x => x.ProjectType)
        .Add("billing_method", x => x.BillingMethod)
        .Add("contact_id", x => x.ContactId)
        .Add("project_manager_user_id", x => x.ProjectManagerUserId)
        .Add("contract_value", x => x.ContractValue)
        .Add("planned_start_date", x => x.PlannedStartDate)
        .Add("planned_end_date", x => x.PlannedEndDate)
        .Add("created_at", x => x.CreatedAt);
}
