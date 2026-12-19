// <copyright file="GoalLevels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The levels of a goal: a goal cascades from a goal of a higher level (company, then team, then employee).</summary>
public static class GoalLevels
{
    /// <summary>A goal of the whole company.</summary>
    public const string Company = "company";

    /// <summary>A goal of a team.</summary>
    public const string Team = "team";

    /// <summary>A goal of an employee.</summary>
    public const string Employee = "employee";

    /// <summary>Gets every level, from the highest to the lowest.</summary>
    public static IReadOnlyList<string> All { get; } = [Company, Team, Employee];

    /// <summary>Gets the rank of a level: the lower the rank, the higher the level.</summary>
    /// <param name="level">The level.</param>
    /// <returns>The rank, zero for the company.</returns>
    public static int Rank(string level) => level switch
    {
        Company => 0,
        Team => 1,
        _ => 2,
    };
}
