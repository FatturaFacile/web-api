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
}
