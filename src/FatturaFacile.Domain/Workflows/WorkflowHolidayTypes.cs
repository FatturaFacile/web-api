// <copyright file="WorkflowHolidayTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Workflows;

/// <summary>The kinds of holidays.</summary>
public static class WorkflowHolidayTypes
{
    /// <summary>A national holiday.</summary>
    public const string National = "national";

    /// <summary>A cantonal holiday.</summary>
    public const string Cantonal = "cantonal";

    /// <summary>The patron saint of a city.</summary>
    public const string PatronSaint = "patron_saint";

    /// <summary>A day the company is closed.</summary>
    public const string Company = "company";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [National, Cantonal, PatronSaint, Company];
}
