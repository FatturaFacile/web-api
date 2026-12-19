// <copyright file="OffboardingListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>The columns of the offboarding lists a grid can sort and filter by.</summary>
public static class OffboardingListing
{
    /// <summary>Gets the columns of the templates.</summary>
    public static GridColumnMap<OnboardingTemplate> Templates { get; } = new GridColumnMap<OnboardingTemplate>()
        .Add("id", x => x.Id)
        .Add("name", x => x.Name)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the checklists.</summary>
    public static GridColumnMap<OnboardingChecklist> Checklists { get; } = new GridColumnMap<OnboardingChecklist>()
        .Add("id", x => x.Id)
        .Add("employee_id", x => x.EmployeeId)
        .Add("reference_date", x => x.ReferenceDate)
        .Add("completed_at", x => x.CompletedAt)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the exit interviews.</summary>
    public static GridColumnMap<ExitInterview> Interviews { get; } = new GridColumnMap<ExitInterview>()
        .Add("id", x => x.Id)
        .Add("employee_id", x => x.EmployeeId)
        .Add("conducted_on", x => x.ConductedOn)
        .Add("reason_code", x => x.ReasonCode)
        .Add("satisfaction_rating", x => x.SatisfactionRating)
        .Add("created_at", x => x.CreatedAt);
}
