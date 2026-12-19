// <copyright file="RosterCoverageCellDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The coverage of a template on a day: an open shift is a gap.</summary>
public sealed record RosterCoverageCellDto
{
    /// <summary>Gets the local day.</summary>
    public DateOnly Date { get; init; }

    /// <summary>Gets the template.</summary>
    public Guid ShiftTemplateId { get; init; }

    /// <summary>Gets the number of shifts with an employee.</summary>
    public int Assigned { get; init; }

    /// <summary>Gets the number of open shifts.</summary>
    public int Open { get; init; }

    /// <summary>Gets the share of the shifts that have an employee.</summary>
    public decimal CoverageRatio { get; init; }

    /// <summary>Gets the level: ok, low or critical.</summary>
    public string Level { get; init; } = string.Empty;
}
