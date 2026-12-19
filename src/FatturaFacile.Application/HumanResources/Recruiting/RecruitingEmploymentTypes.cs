// <copyright file="RecruitingEmploymentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The employment types of a job opening.</summary>
public static class RecruitingEmploymentTypes
{
    /// <summary>Gets the employment types.</summary>
    public static IReadOnlyList<string> All { get; } = ["full_time", "part_time", "contractor", "apprentice", "seasonal"];
}
