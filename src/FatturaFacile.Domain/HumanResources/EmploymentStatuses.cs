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

    /// <summary>Suspended for a period.</summary>
    public const string Suspended = "suspended";

    /// <summary>On parental leave.</summary>
    public const string ParentalLeave = "parental_leave";

    /// <summary>The employment has ended.</summary>
    public const string Terminated = "terminated";

    /// <summary>Gets the statuses of employees who have left or are leaving.</summary>
    public static IReadOnlyList<string> Departed { get; } = [Terminated, "offboarding", "retired"];

    /// <summary>Gets the statuses of employees who are working and paid.</summary>
    public static IReadOnlyList<string> Working { get; } = [Onboarding, Probation, Active, "promoted", "transferred", "rehired"];
}
