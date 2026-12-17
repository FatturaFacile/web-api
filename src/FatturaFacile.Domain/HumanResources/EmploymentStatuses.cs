// <copyright file="EmploymentStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The employment statuses of an <see cref="Employee"/>.</summary>
public static class EmploymentStatuses
{
    /// <summary>Hired without a probation period.</summary>
    public const string Onboarding = "onboarding";

    /// <summary>In the probation period.</summary>
    public const string Probation = "probation";

    /// <summary>Confirmed.</summary>
    public const string Active = "active";

    /// <summary>Gets the statuses of employees who are working and paid.</summary>
    public static IReadOnlyList<string> Working { get; } = [Onboarding, Probation, Active, "promoted", "transferred", "rehired"];
}
