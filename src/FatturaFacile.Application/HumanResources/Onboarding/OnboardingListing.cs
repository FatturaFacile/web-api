// <copyright file="OnboardingListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Onboarding;

/// <summary>The columns of the onboarding lists a grid can sort and filter by.</summary>
public static class OnboardingListing
{
    /// <summary>Gets the columns of the checklists.</summary>
    public static GridColumnMap<OnboardingChecklist> Checklists { get; } = new GridColumnMap<OnboardingChecklist>()
        .Add("id", x => x.Id)
        .Add("employee_id", x => x.EmployeeId)
        .Add("kind", x => x.Kind)
        .Add("completed_at", x => x.CompletedAt);
}
