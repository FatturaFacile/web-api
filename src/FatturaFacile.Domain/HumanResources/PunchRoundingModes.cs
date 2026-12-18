// <copyright file="PunchRoundingModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>How the punches of a schedule group are rounded to the rounding unit.</summary>
public static class PunchRoundingModes
{
    /// <summary>The punch is not rounded.</summary>
    public const string None = "none";

    /// <summary>The punch goes to the nearest unit.</summary>
    public const string Nearest = "nearest";

    /// <summary>The punch is rounded in favour of the employee.</summary>
    public const string EmployeeFavour = "employee_favour";

    /// <summary>The punch is rounded in favour of the employer.</summary>
    public const string EmployerFavour = "employer_favour";

    /// <summary>Gets every mode.</summary>
    public static IReadOnlyList<string> All { get; } = [None, Nearest, EmployeeFavour, EmployerFavour];
}
